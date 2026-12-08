class Solution {
    public int maxRequests(int[] timestamps, int window) {
        int[] times = timestamps.clone();
        Arrays.sort(times);
        int left = 0, best = 0;
        for (int right = 0; right < times.length; right++) {
            while (times[right] - times[left] > window) left++;
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
