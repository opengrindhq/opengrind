class Solution {
    public int findFinalValue(int[] nums, int original) {
        Set<Integer> present = new HashSet<>();
        for (int x : nums) {
            present.add(x);
        }
        while (present.contains(original)) {
            original *= 2;
        }
        return original;
    }
}
