import java.util.Arrays;

class Solution {
    public int maxCoins(int[] piles) {
        Arrays.sort(piles);
        int total = 0;
        int n = piles.length / 3;
        for (int i = n; i < piles.length; i += 2) {
            total += piles[i];
        }
        return total;
    }
}
