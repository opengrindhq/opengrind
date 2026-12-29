class Solution {
    public int partitionArray(int[] nums, int k) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int groups = 0;
        int start = 0; // the first number of the open group, which is its smallest
        boolean open = false;
        for (int x : ordered) {
            int gap = x - start;
            if (!open || gap > k) {
                groups++;
                start = x;
                open = true;
            }
        }
        return groups;
    }
}
