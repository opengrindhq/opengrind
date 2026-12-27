class Solution {
    public boolean aliceWins(int[] stones) {
        int[] counts = new int[3];
        for (int value : stones) {
            int kind = value % 3;
            counts[kind]++;
        }
        int zeros = counts[0], ones = counts[1], twos = counts[2];
        if (zeros % 2 == 0) return ones >= 1 && twos >= 1;
        return Math.abs(ones - twos) > 2;
    }
}
