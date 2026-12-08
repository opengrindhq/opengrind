class Solution {
    public int sumFourDivisors(int[] nums) {
        int limit = 0;
        for (int value : nums) limit = Math.max(limit, value);
        int[] count = new int[limit + 1];
        int[] sum = new int[limit + 1];
        for (int d = 1; d <= limit; d++) {
            for (int multiple = d; multiple <= limit; multiple += d) {
                count[multiple]++;
                sum[multiple] += d;
            }
        }
        int total = 0;
        for (int value : nums) {
            if (count[value] == 4) total += sum[value];
        }
        return total;
    }
}
