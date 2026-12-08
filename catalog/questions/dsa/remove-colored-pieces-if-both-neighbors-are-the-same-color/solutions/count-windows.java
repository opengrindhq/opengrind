class Solution {
    public boolean winnerOfGame(String colors) {
        int aliceMoves = 0, bobMoves = 0;
        for (int i = 1; i + 1 < colors.length(); i++) {
            char left = colors.charAt(i - 1), mid = colors.charAt(i), right = colors.charAt(i + 1);
            if (left == 'A' && mid == 'A' && right == 'A') aliceMoves++;
            else if (left == 'B' && mid == 'B' && right == 'B') bobMoves++;
        }
        return aliceMoves > bobMoves;
    }
}
