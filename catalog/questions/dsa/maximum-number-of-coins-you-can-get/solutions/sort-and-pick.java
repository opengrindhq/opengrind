import java.util.Arrays;

class Solution {
    public int maxCoins(int[] piles) {
        Arrays.sort(piles);
        int total = 0;
        int n = piles.length / 3;
        // The n smallest piles go to the third participant.
        for (int i = n; i < piles.length; i += 2) {
            int yours = piles[i]; // the next pile up goes to the first participant
            total += yours;
        }
        return total;
    }
}
