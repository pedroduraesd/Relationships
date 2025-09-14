using System;

namespace RelationshipsOneToOne
{
    public class Cliente
    {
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
                if (value < 10000000000 || value > 99999999999)
                {
                    throw new ArgumentException("O CPF deve conter 11 dígitos");
                }
                _cpf = value;
            }
        }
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
                if (value.Length < 3)
                {
                    throw new ArgumentException("O nome não pode ter menos do que 3 caracteres");
                }
                if (value.Length > 45)
                {
                    throw new ArgumentException("O nome não pode ter mais do que 45 caracteres");
                }
                _nome = value;
            }
        }
        private UInt64? _telefone;
        public UInt64? Telefone
        {
            get
            {
                return _telefone;
            }
            set
            {
                if (value < 1000000000 || value > 99999999999999)
                {
                    throw new ArgumentException("O telefone está inválido");
                }
                if (value is null)
                {
                    throw new ArgumentNullException("O telefone não pode ser nulo");
                }
                _telefone = value;
            }
        }
        private ContaBancaria _contaBancaria;
        public ContaBancaria ContaBancaria
        {
            get
            {
                return _contaBancaria;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("A conta bancária não pode ser nula");
                }
                _contaBancaria = value;
                if (value.Cliente != this)
                {
                    value.Cliente = this;
                }
            }
        }
    }
}
