class Solution {
    public int getMaximumConsecutive(int[] coins) {
        int[] ordered = coins.clone();
        Arrays.sort(ordered);
        long reach = 1;  // every amount below reach is makeable
        for (int c : ordered) {
            if (c > reach) break;
            reach += c;
        }
        return (int) reach;
    }
}
