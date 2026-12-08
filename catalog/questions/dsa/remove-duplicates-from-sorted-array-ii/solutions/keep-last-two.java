class Solution {
    public List<Integer> removeDuplicates(int[] nums) {
        List<Integer> kept = new ArrayList<>();
        for (int x : nums) {
            int n = kept.size();
            // In a sorted list, a value is extra only when the two kept values before it are already equal to it.
            if (n < 2 || kept.get(n - 2) != x) {
                kept.add(x);
            }
        }
        return kept;
    }
}
