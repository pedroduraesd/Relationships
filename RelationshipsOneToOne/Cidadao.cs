using System;

namespace RelationshipsOneToOne
{
    public class Cidadao
    {
        private String? _nome;
        public String? Nome
        {
            get
            {
                return _nome;
            }

            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O nome não pode ser nulo");
                }
                if (value == "")
                {
                    throw new ArgumentException("O nome não pode ser vazio");
                }
                if (value.Length > 45)
                {
                    throw new ArgumentException("O nome não pode ter mais do que 45 caracteres");
                }

                _nome = value;
            }
        }
        private UInt64? _cpf;
        public UInt64? Cpf
        {
            get
            {
                return _cpf;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O CPF não pode ser nulo");
                }
                if (value > 99999999999)
                {
                    throw new ArgumentException("O CPF não pode ter mais do que 11 caracteres");
                }
                if (value < 10000000000)
                {
                    throw new ArgumentException("O CPF não pode ter menos do que 11 caracteres");
                }
                _cpf = value;
            }
        }
        private DateOnly? _nascimento;
        public DateOnly? Nascimento
        {
            get
            {
                return _nascimento;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("A data de nascimento não pode ser nula");
                }
                DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);
                DateOnly dataNascimento = value.Value;

                Int32 Idade = hoje.Year - dataNascimento.Year;

                if (dataNascimento.DayOfYear > hoje.DayOfYear)
                {
                    Idade--;
                }
                if (Idade < 18)
                {
                    throw new ArgumentException("O cidadão deve ter 18 anos ou mais");
                }

                _nascimento = value;
            }
        }
        private CarteiraMotorista? _carteiraMotorista;
        public CarteiraMotorista? CarteiraMotorista
        {
            get
            {
                return _carteiraMotorista;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O campo Carteira de Motorista não pode ser nulo");
                }
                _carteiraMotorista = value;
                if (value.Cidadao != this)
                {
                    value.Cidadao = this;
                }
            }
        }
    }
}
