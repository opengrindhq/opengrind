class Solution {
    public int maxOperations(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        int operations = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int x = entry.getKey();
            int countX = entry.getValue();
            int partner = k - x;
            if (x == partner) {
                operations += countX / 2;
            } else if (x < partner && counts.containsKey(partner)) {
                operations += Math.min(countX, counts.get(partner));
            }
        }
        return operations;
    }
}
