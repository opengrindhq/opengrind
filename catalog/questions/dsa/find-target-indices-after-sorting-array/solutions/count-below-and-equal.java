class Solution {
    public int[] targetIndices(int[] nums, int target) {
        int below = 0, equal = 0;
        for (int v : nums) {
            if (v < target) {
                below++;
            } else if (v == target) {
                equal++;
            }
        }
        int[] positions = new int[equal];
        for (int i = 0; i < equal; i++) {
            positions[i] = below + i;
        }
        return positions;
    }
}
