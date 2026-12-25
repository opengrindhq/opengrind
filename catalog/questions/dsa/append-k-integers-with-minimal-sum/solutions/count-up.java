class Solution {
    public long minimalKSum(int[] nums, int k) {
        Set<Integer> listed = new HashSet<>();
        for (int x : nums) listed.add(x);
        long total = 0;
        int candidate = 1;
        while (k > 0) {
            if (!listed.contains(candidate)) {
                total += candidate;
                k--;
            }
            candidate++;
        }
        return total;
    }
}
