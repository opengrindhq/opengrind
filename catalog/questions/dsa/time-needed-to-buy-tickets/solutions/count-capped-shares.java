class Solution {
    public int timeRequiredToBuy(int[] tickets, int k) {
        int target = tickets[k];
        int total = 0;
        for (int i = 0; i < tickets.length; i++) {
            int t = tickets[i];
            // Anyone behind k misses the last round: k buys before them in it and is done.
            int cap = i <= k ? target : target - 1;
            int share = Math.min(t, cap);
            total += share;
        }
        return total;
    }
}
