using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aluno.Dominio;

namespace Aluno.Repositorio
{
    public abstract class AlunoRepositorio : IAlunoRepositorio
    {
        public void Adicionar() 
        {
            throw new NotImplementedException();
        }

        public List<int> Listar()
        {
            throw new NotImplementedException();
        }
    }
}
