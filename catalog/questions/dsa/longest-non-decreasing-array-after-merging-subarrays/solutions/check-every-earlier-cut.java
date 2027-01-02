class Solution {
    public int longestNondecreasingLength(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1]; // prefix[i]: the sum of the first i numbers
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int[] blocks = new int[n + 1]; // blocks[i]: the most blocks the first i numbers can form
        long[] last = new long[n + 1]; // last[i]: the smallest last block that goes with it
        for (int i = 1; i <= n; i++) {
            int cut = 0; // where the best last block starts
            for (int j = 0; j < i; j++) { // the last block runs from cut j to cut i
                long block = prefix[i] - prefix[j];
                if (block < last[j]) continue; // smaller than the block before it
                if (blocks[j] > blocks[cut] || (blocks[j] == blocks[cut] && prefix[j] > prefix[cut])) {
                    cut = j;
                }
            }
            blocks[i] = blocks[cut] + 1;
            last[i] = prefix[i] - prefix[cut];
        }
        return blocks[n];
    }
}
