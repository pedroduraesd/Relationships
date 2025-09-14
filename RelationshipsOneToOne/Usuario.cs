using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace RelationshipsOneToOne
{
    public class Usuario
    {
        private static readonly Regex _emailRegex = new Regex(@"^(?!\.)[A-Za-z0-9._%+-]+@(?!\.)(?!.*\.\.)[A-Za-z0-9.-]+\.[A-Za-z]{2,}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex _senhaRegex = new Regex("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[!@#$%^&*]).{8,}$", RegexOptions.Compiled);

        private String? _nome;
        public String? Nome
        {
            get
            {
                return _nome;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("O nome não pode ser nulo ou vazio");
                }
                if (value.Length < 3 || value.Length > 45)
                {
                    throw new ArgumentException("O nome precisa ter entre 3 e 45 caracteres");
                }
                _nome = value;
            }
        }
        private String? _email;
        public String? Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("O email não pode ser nulo ou vazio");
                }
                if (!_emailRegex.IsMatch(value))
                {
                    throw new FormatException("O email está inválido");
                }
                _email = value;
            }
        }
        private String? _senha;
        public String? Senha
        {
            get
            {
                return _senha;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("A senha não pode ser nula ou vazia");
                }
                if (!_senhaRegex.IsMatch(value))
                {
                    throw new ArgumentException("A senha está inválida");
                }
                _senha = value;
            }
        }
        private readonly List<Post> _posts = new List<Post>();
        public IReadOnlyList<Post> Posts => _posts.AsReadOnly();
        public void AdicionarPost(Post post)
        {
            if (post is null)
            {
                throw new ArgumentNullException("O post não pode ser nulo");
            }
            if (_posts.Contains(post))
            {
                throw new ArgumentException("Este post já foi adicionado.");
            }
            if (_posts.Any(p => p.Conteudo == post.Conteudo))
            {
                throw new ArgumentException("Já existe um post com este mesmo conteúdo.");
            }
            _posts.Add(post);
            if (post.Usuario != this)
            {
                post.Usuario = this;
            }
        }
        public void RemoverPost(Post post)
        {
            if (post is null)
            {
                throw new ArgumentNullException("O post não pode ser nulo");
            }
            if (!_posts.Contains(post))
            {
                throw new ArgumentException("Este post não pertence a este usuário e não pode ser removido.");
            }
            _posts.Remove(post);
            post.RemoverUsuario(this);
        }
    }
}
