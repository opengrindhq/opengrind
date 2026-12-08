class Solution {
    public int minOperations(int[] nums, int k) {
        HashSet<Integer> greaterVals = new HashSet<>();
        for (int x : nums) {
            if (x < k) {
                return -1;
            }
            if (x > k) {
                greaterVals.add(x);
            }
        }
        return greaterVals.size();
    }
}
