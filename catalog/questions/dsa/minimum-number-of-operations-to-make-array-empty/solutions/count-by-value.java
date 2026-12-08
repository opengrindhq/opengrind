class Solution {
    public int minOperations(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int x : nums) count.merge(x, 1, Integer::sum);
        int total = 0;
        for (int c : count.values()) {
            if (c == 1) return -1;
            total += (c + 2) / 3;
        }
        return total;
    }
}
