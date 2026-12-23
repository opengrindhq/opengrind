class Solution {
    public int[] getSubarrayBeauty(int[] nums, int k, int x) {
        // tally[v + 50] counts the values equal to v in the current run, for v from -50 to 50.
        int[] tally = new int[101];
        int[] beauties = new int[nums.length - k + 1];
        for (int i = 0; i < nums.length; i++) {
            int start = Math.max(0, i - k + 1);  // the run is nums[start..i]
            int entering = nums[i];
            tally[entering + 50]++;
            if (i >= k) {
                int leaving = nums[start - 1];
                tally[leaving + 50]--;
            }
            if (i >= k - 1) {
                int beauty = 0, total = 0;
                for (int index = 0; index < 50; index++) {  // the negative values, -50 up to -1
                    total += tally[index];
                    if (total >= x) {
                        beauty = index - 50;
                        break;
                    }
                }
                beauties[start] = beauty;
            }
        }
        return beauties;
    }
}
