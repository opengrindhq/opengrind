class Solution {
    public List<List<Integer>> topKStream(int[] nums, int k) {
        List<List<Integer>> out = new ArrayList<>();
        for (int end = 1; end <= nums.length; end++) {
            Map<Integer, Integer> counts = new HashMap<>();
            for (int i = 0; i < end; i++) {
                counts.merge(nums[i], 1, Integer::sum);
            }
            List<Integer> ranked = new ArrayList<>(counts.keySet());
            ranked.sort((a, b) -> {
                int countA = counts.get(a), countB = counts.get(b);
                return countA != countB ? Integer.compare(countB, countA) : Integer.compare(a, b);
            });
            out.add(new ArrayList<>(ranked.subList(0, Math.min(k, ranked.size()))));
        }
        return out;
    }
}
