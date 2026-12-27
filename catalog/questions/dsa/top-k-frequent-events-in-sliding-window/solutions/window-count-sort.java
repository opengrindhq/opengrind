class Solution {
    public List<String> topEvents(int[] times, String[] names) {
        Map<String, Integer> counts = new HashMap<>();
        int left = 0;
        for (int right = 0; right < times.length; right++) {
            String name = names[right];
            counts.merge(name, 1, Integer::sum);
            // Drop events that are not after the cutoff, so only the last minute is counted.
            int cutoff = times[right] - 60;
            while (times[left] <= cutoff) {
                String old = names[left];
                counts.merge(old, -1, Integer::sum);
                if (counts.get(old) == 0) {
                    counts.remove(old);
                }
                left++;
            }
        }
        // Highest count first; a tie goes to the name that comes first.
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
