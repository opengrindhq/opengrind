class Solution {
    private void collect(int[] nums, int[] evenGroup, int[] oddGroup) {
        for (int i = 0; i < nums.length; i++) {
            if (i % 2 == 0) {
                evenGroup[i / 2] = nums[i];
            } else {
                oddGroup[i / 2] = nums[i];
            }
        }
    }

    public int[] sortEvenOdd(int[] nums) {
        int n = nums.length;
        int[] evens = new int[(n + 1) / 2];
        int[] odds = new int[n / 2];
        collect(nums, evens, odds);
        int[] result = new int[n];

        // Each group is sorted on its own, so the two never mix.
        Arrays.sort(evens);
        Arrays.sort(odds); // smallest first here, so it is read from its end below

        for (int i = 0; i < n; i++) {
            int k = i / 2; // how many positions of the same group come before i
            result[i] = (i % 2 == 0) ? evens[k] : odds[odds.length - 1 - k];
        }
        return result;
    }
}
