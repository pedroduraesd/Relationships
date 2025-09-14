using System;

namespace RelationshipsOneToOne
{
    public class CarteiraMotorista
    {
        private Categoria? _categoria;
        public Categoria? Categoria
        {
            get
            {
                return _categoria;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("Categoria não pode ser nula");
                }
                _categoria = value;
            }
        }
        private UInt64? _numero;
        public UInt64? Numero
        {
            get
            {
                return _numero;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O número não pode ser nulo");
                }
                _numero = value;
            }

        }
        private DateOnly? _emissao;
        public DateOnly? Emissao
        {
            get
            {
                return _emissao;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("A data de emissão não pode ser nula");
                }
                DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);

                if (value > hoje)
                {
                    throw new ArgumentException("A data de emissão não pode ser futura");
                }
                _emissao = value;
                _validade = value.Value.AddYears(5);
            }
        }
        private DateOnly? _validade;
        public DateOnly? Validade
        {
            get
            {
                return _validade;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("A data de nascimento não pode ser nula");
                }
                DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);
                if (value < hoje)
                {
                    throw new ArgumentException("A data de validade não pode estar no passado.");
                }
                if (value < _emissao)
                {
                    throw new ArgumentException("A data de validade não pode ser anterior à data de emissão");
                }
                _validade = value;
            }
        }
        private Cidadao? _cidadao;
        public Cidadao? Cidadao
        {
            get
            {
                return _cidadao;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O campo cidadão não pode ser nulo");
                }
                _cidadao = value;
            }
        }
        public Boolean IsValida()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);
            return _validade >= hoje;
        }
    }
}
