class Solution {
    public int minimumSeconds(int[] nums) {
        int n = nums.length;
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < n; i++) {
            positions.computeIfAbsent(nums[i], key -> new ArrayList<>()).add(i);
        }
        int best = Integer.MAX_VALUE;
        for (List<Integer> where : positions.values()) {
            int widest = where.get(0) + n - where.get(where.size() - 1);
            for (int k = 1; k < where.size(); k++) {
                widest = Math.max(widest, where.get(k) - where.get(k - 1));
            }
            best = Math.min(best, widest / 2);
        }
        return best;
    }
}
