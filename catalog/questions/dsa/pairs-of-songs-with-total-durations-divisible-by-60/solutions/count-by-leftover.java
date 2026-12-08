class Solution {
    public int numPairsDivisibleBy60(int[] time) {
        int[] counts = new int[60];
        int total = 0;
        for (int t : time) {
            int r = t % 60;
            total += counts[(60 - r) % 60];
            counts[r]++;
        }
        return total;
    }
}
