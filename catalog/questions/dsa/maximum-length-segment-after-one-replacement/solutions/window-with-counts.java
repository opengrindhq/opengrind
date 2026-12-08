class Solution {
    public int maxConsistentSegment(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        int left = 0, most = 0, best = 0;
        for (int right = 0; right < arr.length; right++) {
            int c = counts.merge(arr[right], 1, Integer::sum);
            most = Math.max(most, c);
            if (right - left + 1 - most > 1) {
                counts.merge(arr[left], -1, Integer::sum);
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
