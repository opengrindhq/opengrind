class Solution {
    public boolean canJump(int[] nums) {
        int last = nums.length - 1;
        boolean[] seen = new boolean[nums.length];
        seen[0] = true;
        int[] toVisit = new int[nums.length];
        int size = 0;
        toVisit[size++] = 0;
        while (size > 0) {
            int i = toVisit[--size];
            if (i == last) {
                return true;
            }
            for (int step = 1; step <= nums[i]; step++) {
                int j = i + step;
                if (j > last) {
                    break;
                }
                if (!seen[j]) {
                    seen[j] = true;
                    toVisit[size++] = j;
                }
            }
        }
        return false;
    }
}
