class Solution {
    public boolean canAliceWin(int n) {
        int need = 10;
        boolean bobToMove = false;
        while (need > 0 && n >= need) {
            n -= need;
            need--;
            bobToMove = !bobToMove;
        }
        // When the loop stops, the player whose turn it is can't take it and loses.
        return bobToMove;
    }
}
