using System;


namespace RelationshipsOneToOne
{
    public class Post
    {
        public Post()
        {
            _publicacao = DateTime.Now;
            _curtidas = 0;
        }
        private String? _conteudo;
        public String? Conteudo
        {
            get
            {
                return _conteudo;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("O conteúdo do post não pode ser nulo ou vazio");
                }
                _conteudo = value;
                if (value.Length < 1 || value.Length > 200)
                {
                    throw new ArgumentException("O conteúdo do post deve ter entre 1 e 200 caracteres");
                }
                _conteudo = value;
            }
        }
        private DateTime _publicacao;
        public DateTime Publicacao
        {
            get
            {
                return _publicacao;
            }
            set
            {
                _publicacao = value;
            }
        }
        private UInt32? _curtidas;
        public UInt32? Curtidas
        {
            get
            {
                return _curtidas;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("O número de curtidas não pode ser menor que zero");
                }
                if (value is null)
                {
                    throw new ArgumentNullException("O número de curtidas não pode ser nulo");
                }
                _curtidas = value;
            }
        }
        private Usuario? _usuario;
        public Usuario? Usuario
        {
            get
            {
                return _usuario;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("Uma postagem não pode ser feita sem um usuário associado");
                }
                if (_usuario is not null && _usuario != value)
                {
                    throw new InvalidOperationException("Este post já pertence a outro usuário.");
                }
                _usuario = value;
            }
        }
        public void AdicionarCurtida()
        {
            if (_usuario is null)
            {
                throw new InvalidOperationException("Um post sem usuário não pode receber curtidas.");
            }
            _curtidas++;
        }
        public void RemoverCurtida()
        {
            if (_usuario is null)
            {
                throw new InvalidOperationException("O post não pode ter curtidas removidas se não tiver um usuário.");
            }
            if (_curtidas > 0)
            {
                _curtidas--;
            }
            else
            {
                throw new InvalidOperationException("Não é possível remover curtidas de um post com 0 curtidas.");
            }
        }
        public void RemoverUsuario(Usuario usuario)
        {
            if (_usuario != usuario)
            {
                throw new InvalidOperationException("Não é possível remover um usuário diferente.");
            }
            _usuario = null;
        }
    }
}
