class Solution {
    public List<String> nonzeroSums(String[] keys, int[] values) {
        Map<String, Long> totals = new HashMap<>();
        for (int i = 0; i < keys.length; i++) {
            totals.merge(keys[i], (long) values[i], Long::sum);
        }
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Long> entry : totals.entrySet()) {
            if (entry.getValue() != 0) out.add(entry.getKey());
        }
        Collections.sort(out);
        return out;
    }
}
