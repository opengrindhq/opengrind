class Solution {
    public boolean circularArrayLoop(int[] nums) {
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            boolean forward = nums[start] > 0;
            int nxt = start;
            for (int step = 1; step <= n; step++) {
                int cur = nxt;
                if ((nums[cur] > 0) != forward) break;
                nxt = Math.floorMod(cur + nums[cur], n);
                if (nxt == cur) break;
                if (nxt == start) return true;
            }
        }
        return false;
    }
}
