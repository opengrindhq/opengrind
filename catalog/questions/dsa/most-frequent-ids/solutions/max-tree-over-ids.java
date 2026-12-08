class Solution {
    public long[] mostFrequentIDs(int[] nums, int[] freq) {
        int size = 1 << 17;
        long[] best = new long[2 * size];
        long[] count = new long[size];
        long[] answer = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            count[x] += freq[i];
            int node = size + x;
            best[node] = count[x];
            for (node /= 2; node >= 1; node /= 2) {
                best[node] = Math.max(best[2 * node], best[2 * node + 1]);
            }
            answer[i] = best[1];
        }
        return answer;
    }
}
