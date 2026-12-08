class Solution {
    public int getMaximumConsecutive(int[] coins) {
        int[] sorted = coins.clone();
        Arrays.sort(sorted);
        long reach = 1;  // every amount below reach is makeable
        for (int c : sorted) {
            if (c > reach) break;
            reach += c;
        }
        return (int) reach;
    }
}
