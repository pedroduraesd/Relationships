using System;

namespace RelationshipsOneToOne
{
    public class ContaBancaria
    {
        private UInt32? _numero;
        public UInt32? Numero
        {
            get
            {
                return _numero;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O número da conta não pode ser nulo");
                }
                if (value < 10000000 || value > 99999999)
                {
                    throw new ArgumentException("O número da conta deve conter 8 dígitos");
                }
                _numero = value;
            }
        }
        private Decimal? _saldo;
        public Decimal? Saldo
        {
            get
            {
                return _saldo;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O saldo não pode ser nulo");
                }

                if (Limite is null)
                {
                    if (value < 0)
                    {
                        throw new ArgumentException("O saldo não pode ser negativo quando não há limite definido.");
                    }
                }
                else if (value < Limite * -1)
                {
                    throw new ArgumentException("O saldo não pode ser menor que o limite");
                }

                _saldo = value;
            }
        }
        private Decimal? _limite;
        public Decimal? Limite
        {
            get
            {
                return _limite;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("O limite não pode ser negativo");
                }
                if (value > 5000)
                {
                    throw new ArgumentException("O limite não pode ser maior que 5000");
                }
                if (value is null)
                {
                    throw new ArgumentNullException("O limite não pode ser nulo");
                }
                _limite = value;
            }
        }
        private DateTime? _abertura;
        public DateTime? Abertura
        {
            get
            {
                return _abertura;
            }
            set
            {
                DateTime agora = DateTime.Now;
                if (value > agora)
                {
                    throw new ArgumentException("A data de abertura da conta não pode ser futura");
                }
                if (value is null)
                {
                    throw new ArgumentNullException("A data de abertura da conta não pode ser nula");
                }
                _abertura = value;
            }
        }
        private Cliente _cliente;
        public Cliente Cliente
        {
            get
            {
                return _cliente;
            }
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException("O cliente não pode ser nulo");
                }
                _cliente = value;
            }
        }
        public void Sacar(Decimal valor)
        {
            if (valor <= 0)
            {
                throw new InvalidOperationException("Não é possível fazer o saque de um valor negativo");
            }
            if (Saldo - valor < Limite * -1)
            {
                throw new InvalidOperationException("Não é possível efetuar saques que deixem o saldo abaixo do limite");
            }
            if (Limite is null)
            {
                throw new InvalidOperationException("Não é possível fazer um saque sem um limite definido");
            }
            if (Saldo is null)
            {
                throw new InvalidOperationException("Não é possível fazer um saque sem saldo");
            }
            Saldo = Saldo - valor;
        }
        public void Depositar(Decimal valor)
        {
            if (Saldo is null)
            {
                throw new InvalidOperationException("Não é possível fazer um depósito sem um saldo definido");
            }
            Saldo = Saldo + valor;
        }
    }
}
