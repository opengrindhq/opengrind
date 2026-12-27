class Solution {
    public int maxRequests(int[] timestamps, int window) {
        int[] times = timestamps.clone();
        Arrays.sort(times);
        int left = 0, best = 0;
        for (int right = 0; right < times.length; right++) {
            int span = times[right] - times[left];
            while (span > window) {  // too far for times[left], and later times are farther still
                left++;
                span = times[right] - times[left];
            }
            int count = right - left + 1;
            best = Math.max(best, count);
        }
        return best;
    }
}
