class Solution {
    public int minOperations(int[] nums) {
        Set<Integer> values = new HashSet<>();
        for (int value : nums) values.add(value);
        int total = 0;
        for (int value : values) {
            int count = 0;
            for (int other : nums) {
                if (other == value) count++;
            }
            if (count == 1) return -1;
            int moves = (count + 2) / 3;
            total += moves;
        }
        return total;
    }
}
