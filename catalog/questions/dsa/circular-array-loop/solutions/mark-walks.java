class Solution {
    public boolean circularArrayLoop(int[] nums) {
        int n = nums.length;
        // The start of the walk that reached each index first, or -1 if no walk has.
        int[] owner = new int[n];
        Arrays.fill(owner, -1);
        for (int start = 0; start < n; start++) {
            if (owner[start] != -1) continue;
            boolean forward = nums[start] > 0;
            int cur = start;
            while (true) {
                if (owner[cur] == start) return true;
                if (owner[cur] != -1 || (nums[cur] > 0) != forward) break;
                owner[cur] = start;
                int nxt = Math.floorMod(cur + nums[cur], n);
                if (nxt == cur) break;
                cur = nxt;
            }
        }
        return false;
    }
}
