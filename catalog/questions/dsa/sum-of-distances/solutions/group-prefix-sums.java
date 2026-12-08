class Solution {
    public long[] distance(int[] nums) {
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            positions.computeIfAbsent(nums[i], v -> new ArrayList<>()).add(i);
        }
        long[] arr = new long[nums.length];
        for (List<Integer> group : positions.values()) {
            long m = group.size();
            long total = 0;
            for (int i : group) total += i;
            long before = 0;  // the sum of the positions already passed in this group
            for (int p = 0; p < group.size(); p++) {
                long i = group.get(p);
                long left = i * p - before;
                long right = (total - before - i) - i * (m - 1 - p);
                arr[(int) i] = left + right;
                before += i;
            }
        }
        return arr;
    }
}
