class Solution {
    public String bestPrefix(String[] strings) {
        int n = strings.length;
        Map<String, Integer> counts = new HashMap<>();
        for (String s : strings) {
            int length = s.length();
            if (length >= n) {
                String prefix = s.substring(0, n);
                counts.merge(prefix, 1, Integer::sum);
            }
        }
        if (counts.isEmpty()) return "a".repeat(n);
        String best = "";
        int most = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String candidate = entry.getKey();
            int saved = entry.getValue() * n;
            if (saved > most || (saved == most && candidate.compareTo(best) < 0)) {
                best = candidate;
                most = saved;
            }
        }
        return best;
    }
}
