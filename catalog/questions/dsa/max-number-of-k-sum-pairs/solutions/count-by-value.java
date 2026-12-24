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
            int countPartner = counts.getOrDefault(partner, 0);
            int pairs = 0;  // a pair is counted once, at the smaller value
            if (x == partner) {
                pairs = countX / 2;  // each pair takes two copies
            } else if (x < partner) {
                pairs = Math.min(countX, countPartner);
            }
            operations += pairs;
        }
        return operations;
    }
}
