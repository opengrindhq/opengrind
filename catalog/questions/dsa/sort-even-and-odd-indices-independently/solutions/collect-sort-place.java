class Solution {
    public int[] sortEvenOdd(int[] nums) {
        int n = nums.length;
        int[] evens = new int[(n + 1) / 2];
        int[] odds = new int[n / 2];
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) {
                evens[i / 2] = nums[i];
            } else {
                odds[i / 2] = nums[i];
            }
        }
        Arrays.sort(evens);
        Arrays.sort(odds);
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            // The odd values are read from the largest down.
            result[i] = (i % 2 == 0) ? evens[i / 2] : odds[odds.length - 1 - i / 2];
        }
        return result;
    }
}
