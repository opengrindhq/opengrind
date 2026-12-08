class Solution {
    public double minimumAverage(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int smallestSum = Integer.MAX_VALUE;
        for (int i = 0; i < n / 2; i++) {
            smallestSum = Math.min(smallestSum, values[i] + values[n - 1 - i]);
        }
        return smallestSum / 2.0;
    }
}
