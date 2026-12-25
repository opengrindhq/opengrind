class Solution {
    public int countElements(int[] nums) {
        int count = 0;
        for (int x : nums) {
            boolean hasSmaller = false, hasGreater = false;
            for (int y : nums) {
                if (y < x) hasSmaller = true;
                if (y > x) hasGreater = true;
            }
            if (hasSmaller && hasGreater) count++;
        }
        return count;
    }
}
