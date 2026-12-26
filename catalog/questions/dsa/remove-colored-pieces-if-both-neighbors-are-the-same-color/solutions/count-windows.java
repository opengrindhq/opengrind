class Solution {
    public boolean winnerOfGame(String colors) {
        int aliceMoves = 0, bobMoves = 0;
        for (int mid = 1; mid + 1 < colors.length(); mid++) {
            int left = mid - 1, right = mid + 1;
            String triple = colors.substring(left, right + 1);
            if (triple.equals("AAA")) aliceMoves++;
            else if (triple.equals("BBB")) bobMoves++;
        }
        // Each removal takes one move from its owner and gives none to the other, so the winner is decided here.
        return aliceMoves > bobMoves;
    }
}
