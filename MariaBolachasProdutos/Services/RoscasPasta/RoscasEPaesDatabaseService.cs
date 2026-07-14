using MariaBolachasProdutos.Database;

namespace MariaBolachasProdutos.Services.RoscasPasta
{
    public class RoscasEPaesDatabaseService : IRoscasEPaesInterface
    {
        private ApplicationDbContext context;

        public RoscasEPaesDatabaseService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public void AdicionarRoscasEPaes(RoscasEPaes novaRosca)
        {
            context.RoscasEPaes.Add(novaRosca);
            context.SaveChanges();
        }

       
        
        
        public RoscasEPaes AtualizarRoscasEPaes(int ID, RoscasEPaes roscaAtualizada)
        {
            throw new NotImplementedException();
        }

        public List<RoscasEPaes> ObterRoscasEPaes()
        {
            throw new NotImplementedException();
        }

        public RoscasEPaes ObterRoscasEPaesPorID(int ID)
        {
            throw new NotImplementedException();
        }

        public bool RemoverRoscasEPaes(int ID)
        {
            throw new NotImplementedException();
        }
    }
}