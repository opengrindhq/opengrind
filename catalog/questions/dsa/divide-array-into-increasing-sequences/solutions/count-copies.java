class Solution {
    public String divideIntoIncreasing(int[] nums, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        int most = 0;
        long need = 0;
        for (int x : nums) {
            int c = counts.merge(x, 1, Integer::sum);
            if (c > most) {
                most = c;              // one more copy, one more subsequence
                need = (long) most * k;  // and k more places to fill
            }
        }
        return need <= nums.length ? "YES" : "NO";
    }
}
