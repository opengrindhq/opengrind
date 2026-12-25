class Solution {
    public int findLHS(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            int copies = counts.getOrDefault(x, 0) + 1;
            counts.put(x, copies);
        }
        int best = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int copies = entry.getValue();
            int partner = value + 1;
            int length = 0;
            if (counts.containsKey(partner)) {
                int partnerCopies = counts.get(partner);
                length = copies + partnerCopies;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
