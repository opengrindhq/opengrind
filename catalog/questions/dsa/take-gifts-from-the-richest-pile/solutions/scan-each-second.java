class Solution {
    public long pickGifts(int[] gifts, int k) {
        int[] piles = gifts.clone();
        for (int second = 0; second < k; second++) {
            int pick = 0;
            for (int i = 1; i < piles.length; i++) {
                if (piles[i] > piles[pick]) pick = i;  // a tie keeps the earlier pile; either gives the same total
            }
            int before = piles[pick];
            int after = (int) Math.sqrt(before);
            piles[pick] = after;
        }
        long total = 0;
        for (int pile : piles) total += pile;
        return total;
    }
}
