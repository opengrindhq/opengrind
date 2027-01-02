class Solution {
    public List<String> nonzeroSums(String[] keys, int[] values) {
        Map<String, Long> totals = new HashMap<>();
        for (int i = 0; i < keys.length; i++) {
            totals.merge(keys[i], (long) values[i], Long::sum);
        }
        List<String> kept = new ArrayList<>();
        for (Map.Entry<String, Long> entry : totals.entrySet()) {
            String name = entry.getKey();
            long total = entry.getValue();
            if (total != 0) kept.add(name);
        }
        Collections.sort(kept);
        return kept;
    }
}
