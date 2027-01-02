class Solution {
    public int countValidSelections(int[] nums) {
        int n = nums.length;
        int count = 0;
        for (int start = 0; start < n; start++) {
            if (nums[start] != 0) continue;
            for (int direction : new int[] {1, -1}) {
                int[] work = nums.clone();
                int curr = start, step = direction;
                while (0 <= curr && curr < n) {
                    if (work[curr] == 0) {
                        curr += step;
                    } else {
                        work[curr] -= 1;
                        step = -step;
                        curr += step;
                    }
                }
                boolean allZero = true;
                for (int x : work) {
                    if (x != 0) allZero = false;
                }
                if (allZero) count += 1;
            }
        }
        return count;
    }
}
