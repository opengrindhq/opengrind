class Solution {
    public int minRemoval(int[] nums) {
        int n = nums.length;
        Map<Integer, Integer> last = new HashMap<>();
        for (int i = 0; i < n; i++) last.put(nums[i], i);
        int start = n;
        Set<Integer> seen = new HashSet<>();
        while (start > 0 && !seen.contains(nums[start - 1])) {
            start--;
            seen.add(nums[start]);
        }
        int best = start;
        int required = 0;
        seen.clear();
        for (int p = 1; p <= n; p++) {
            int v = nums[p - 1];
            if (seen.contains(v)) break;
            seen.add(v);
            required = Math.max(required, last.get(v) + 1);
            int j = Math.max(start, Math.max(required, p));
            best = Math.min(best, j - p);
        }
        return best;
    }
}
