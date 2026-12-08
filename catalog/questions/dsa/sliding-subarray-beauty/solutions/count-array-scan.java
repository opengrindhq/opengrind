class Solution {
    public int[] getSubarrayBeauty(int[] nums, int k, int x) {
        int[] tally = new int[101];
        int[] beauties = new int[nums.length - k + 1];
        int out = 0;
        for (int i = 0; i < nums.length; i++) {
            tally[nums[i] + 50]++;
            if (i >= k) tally[nums[i - k] + 50]--;
            if (i >= k - 1) {
                int beauty = 0, running = 0;
                for (int index = 0; index < 50; index++) {  // the negative values, -50 up to -1
                    running += tally[index];
                    if (running >= x) {
                        beauty = index - 50;
                        break;
                    }
                }
                beauties[out++] = beauty;
            }
        }
        return beauties;
    }
}
