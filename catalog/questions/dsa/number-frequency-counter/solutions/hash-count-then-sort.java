class Solution {
    public List<String> countFrequencies(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) counts.merge(x, 1, Integer::sum);
        List<Integer> keys = new ArrayList<>(counts.keySet());
        Collections.sort(keys);
        List<String> out = new ArrayList<>();
        for (int k : keys) out.add(k + "->" + counts.get(k));
        return out;
    }
}
