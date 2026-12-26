class Solution {
    public boolean divideArray(int[] nums) {
        Set<Integer> odd = new HashSet<>(); // the values waiting for a partner
        for (int x : nums) {
            if (!odd.remove(x)) { // remove is false when x is not in the set
                odd.add(x);
            }
        }
        return odd.isEmpty();
    }
}
