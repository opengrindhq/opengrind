class Solution {
    public int findUnpaired(int[] nums, int k) {
        Set<Integer> present = new HashSet<>();
        for (int x : nums) present.add(x);
        for (int x : nums) {
            if (!present.contains(x ^ k)) return x;
        }
        return -1;
    }
}
