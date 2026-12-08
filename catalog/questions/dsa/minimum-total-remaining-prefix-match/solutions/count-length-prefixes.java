class Solution {
    public String bestPrefix(String[] strings) {
        int n = strings.length;
        TreeMap<String, Integer> counts = new TreeMap<>();
        for (String s : strings) {
            if (s.length() >= n) {
                counts.merge(s.substring(0, n), 1, Integer::sum);
            }
        }
        if (counts.isEmpty()) {
            char[] filler = new char[n];
            Arrays.fill(filler, 'a');
            return new String(filler);
        }
        int best = 0;
        for (int c : counts.values()) best = Math.max(best, c);
        for (Map.Entry<String, Integer> e : counts.entrySet()) {
            if (e.getValue() == best) return e.getKey();
        }
        return "";
    }
}
