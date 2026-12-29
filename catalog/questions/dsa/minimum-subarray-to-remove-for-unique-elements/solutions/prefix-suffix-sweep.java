class Solution {
    public int minRemoval(int[] nums) {
        int n = nums.length;
        Map<Integer, Integer> last = new HashMap<>();  // value -> the last position it appears at
        for (int i = 0; i < n; i++) last.put(nums[i], i);
        int start = n;
        Set<Integer> seen = new HashSet<>();
        while (start > 0 && !seen.contains(nums[start - 1])) {
            start--;
            seen.add(nums[start]);
        }
        // nums[start..] is the longest back with no repeat. Cutting everything before it works.
        int best = start;
        int j = start;  // the back that stays starts at j
        int required = 0;
        seen.clear();
        for (int p = 1; p <= n; p++) {
            int v = nums[p - 1];  // the front that stays is the first p values
            if (seen.contains(v)) break;
            seen.add(v);
            int lastCopy = last.get(v);
            required = Math.max(required, lastCopy + 1);  // the back must start past every copy of a front value
            j = Math.max(start, Math.max(required, p));
            int removed = j - p;
            best = Math.min(best, removed);
        }
        return best;
    }
}
