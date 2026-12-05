public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
      List<(int a, int b)> dominoesList = (List<(int,int)>)dominoes.ToList();

        int startNumber = 0;
        List<bool> isPlaced = Enumerable.Repeat(false, dominoesList.Count).ToList();


        if(dominoesList.Count == 0) return true;

       
        
        

        return Search(dominoesList, isPlaced, 0,0,0);;
    }

    public static (int, int) Flip ((int first, int second) domino) => (domino.second, domino.first);

    public static bool Search(List<(int, int)> dominoesList, List<bool> isPlaced, int startNumber, int currentEnd, int placedCount){
        //1. Every Stoned Placed, clean up the callstack
        if(placedCount == dominoesList.Count) return currentEnd == startNumber;

        //2. Otherwise, try stones
        for(int i = 0; i < dominoesList.Count; i++)
        {
            if(isPlaced[i]) continue; //skip this one, its already on the track

            (int a, int b) domino = dominoesList[i];

            //Case A : First domino in chain
            if(placedCount == 0) {
                //try a, b
                isPlaced[i] = true;
                if(Search(dominoesList, isPlaced, domino.a, domino.b, 1)) {
                    return true;   
                }
                isPlaced[i] = false;

                if (domino.a != domino.b) {
                    (int a, int b) flippedPiece = Flip(domino);
                    isPlaced[i] = true;
                    if(Search(dominoesList, isPlaced, flippedPiece.a, flippedPiece.b, 1 )) {
                       return true; 
                    }
                    isPlaced[i] = false;
                }  
            }
            else {
                if (domino.a == currentEnd) {
                    isPlaced[i] = true;
                    if(Search(dominoesList, isPlaced, startNumber, domino.b, placedCount +1)) {
                        return true;
                    }
                    isPlaced[i] = false;
                }
                if(domino.a != domino.b && domino.b == currentEnd){
                    (int a , int b) flippedPiece = Flip(domino);
                    if(flippedPiece.a == currentEnd) {
                        isPlaced[i] = true;
                        if(Search(dominoesList, isPlaced, startNumber, flippedPiece.b, placedCount +1 )) {
                            return true;
                        }
                        isPlaced[i] = false;
                    }
                }
            }
        }
        return false;
    }
}