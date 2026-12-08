class Solution {
    public boolean divideArray(int[] nums) {
        Set<Integer> odd = new HashSet<>();
        for (int x : nums) {
            if (!odd.remove(x)) {
                odd.add(x);
            }
        }
        return odd.isEmpty();
    }
}
