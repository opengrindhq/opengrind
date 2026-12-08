class Solution {
    public List<String> topEvents(int[] times, String[] names) {
        Map<String, Integer> counts = new HashMap<>();
        int left = 0;
        for (int right = 0; right < times.length; right++) {
            counts.merge(names[right], 1, Integer::sum);
            while (times[left] <= times[right] - 60) {
                String old = names[left];
                if (counts.merge(old, -1, Integer::sum) == 0) {
                    counts.remove(old);
                }
                left++;
            }
        }
        List<Map.Entry<String, Integer>> ranked = new ArrayList<>(counts.entrySet());
        ranked.sort((a, b) -> {
            if (!a.getValue().equals(b.getValue())) {
                return b.getValue() - a.getValue();
            }
            return a.getKey().compareTo(b.getKey());
        });
        List<String> result = new ArrayList<>();
        for (int i = 0; i < ranked.size() && i < 3; i++) {
            result.add(ranked.get(i).getKey());
        }
        return result;
    }
}
