class Solution {
    public boolean canAliceWin(int n) {
        int need = 10;
        boolean bobToMove = false;
        while (need > 0 && n >= need) {
            n -= need;
            need--;
            bobToMove = !bobToMove;
        }
        return bobToMove;
    }
}
