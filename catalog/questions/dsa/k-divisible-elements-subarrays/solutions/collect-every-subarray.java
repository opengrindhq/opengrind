class Solution {
    public int countDistinct(int[] nums, int k, int p) {
        HashSet<List<Integer>> seen = new HashSet<>();
        for (int start = 0; start < nums.length; start++) {
            for (int end = start; end < nums.length; end++) {
                List<Integer> part = new ArrayList<>();
                int divisible = 0;
                for (int i = start; i <= end; i++) {
                    int x = nums[i];
                    part.add(x);
                    if (x % p == 0) divisible++;
                }
                if (divisible <= k) seen.add(part);
            }
        }
        return seen.size();
    }
}
