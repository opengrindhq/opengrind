class Solution {
    public int minCostToMoveChips(int[] position) {
        int odd = 0;
        for (int p : position) {
            if (p % 2 != 0) {
                odd++;
            }
        }
        int even = position.length - odd;
        return Math.min(odd, even); // the smaller group changes sides, one paid step per chip
    }
}
