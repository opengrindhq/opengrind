class Solution {
    public int partitionArray(int[] nums, int k) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int groups = 0;
        int start = 0;
        boolean open = false;
        for (int x : sorted) {
            if (!open || x - start > k) {
                groups++;
                start = x;
                open = true;
            }
        }
        return groups;
    }
}
