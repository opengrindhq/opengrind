class Solution {
    public int minOperations(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) counts.merge(value, 1, Integer::sum);
        int total = 0;
        for (int count : counts.values()) {
            if (count == 1) return -1;
            // A third of the copies, rounded up: triples, and pairs for what is left over.
            int moves = (count + 2) / 3;
            total += moves;
        }
        return total;
    }
}
