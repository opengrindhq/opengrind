class Solution {
    public long[] mostFrequentIDs(int[] nums, int[] freq) {
        int size = 1 << 17; // IDs go up to 10^5, so 2^17 boxes are enough
        // best[size + id] is that ID's count; every other place holds the larger of the two it joins
        long[] best = new long[2 * size];
        long[] count = new long[size];
        long[] answer = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i], f = freq[i];
            count[x] += f;
            long copies = count[x];
            int node = size + x;
            best[node] = copies;
            for (node /= 2; node >= 1; node /= 2) {
                best[node] = Math.max(best[2 * node], best[2 * node + 1]);
            }
            long top = best[1];
            answer[i] = top;
        }
        return answer;
    }
}
