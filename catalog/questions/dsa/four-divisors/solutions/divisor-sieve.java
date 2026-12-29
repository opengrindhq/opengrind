class Solution {
    public int sumFourDivisors(int[] nums) {
        int limit = 0;
        for (int value : nums) limit = Math.max(limit, value);
        int[] divisorCount = new int[limit + 1];
        int[] divisorSum = new int[limit + 1];
        for (int d = 1; d <= limit; d++) {
            for (int multiple = d; multiple <= limit; multiple += d) {
                divisorCount[multiple]++;
                divisorSum[multiple] += d;
            }
        }
        int total = 0;
        for (int value : nums) {
            if (divisorCount[value] == 4) total += divisorSum[value];
        }
        return total;
    }
}
