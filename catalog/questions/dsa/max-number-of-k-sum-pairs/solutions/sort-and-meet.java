class Solution {
    public int maxOperations(int[] nums, int k) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int low = 0, high = ordered.length - 1;
        int operations = 0;
        while (low < high) {
            int small = ordered[low], large = ordered[high];
            int total = small + large;
            if (total == k) {
                operations++;
                low++;
                high--;
            } else if (total < k) {
                low++;  // small is short of k even with the largest number left
            } else {
                high--;  // large is over k even with the smallest number left
            }
        }
        return operations;
    }
}
