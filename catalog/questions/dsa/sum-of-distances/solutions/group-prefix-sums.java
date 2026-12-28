class Solution {
    public long[] distance(int[] nums) {
        Map<Integer, List<Integer>> positions = new HashMap<>();  // value -> its positions, in increasing order
        for (int j = 0; j < nums.length; j++) {
            positions.computeIfAbsent(nums[j], v -> new ArrayList<>()).add(j);
        }
        long[] arr = new long[nums.length];
        for (List<Integer> group : positions.values()) {
            long m = group.size();
            long total = 0;
            for (int i : group) total += i;
            long before = 0;  // the sum of the positions already passed in this group
            for (int p = 0; p < m; p++) {
                long i = group.get(p);
                long ahead = m - 1 - p;  // p positions are passed, this many are still ahead
                long after = total - before - i;  // the sum of the positions still ahead
                long leftBlock = p * i;
                long rightBlock = ahead * i;
                long left = leftBlock - before;
                long right = after - rightBlock;
                arr[(int) i] = left + right;
                before += i;
            }
        }
        return arr;
    }
}
