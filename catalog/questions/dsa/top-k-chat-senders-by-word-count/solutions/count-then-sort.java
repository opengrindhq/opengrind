class Solution {
    public List<String> topKSenders(String[] senders, String[] texts, int k) {
        Map<String, Integer> totals = new HashMap<>();
        for (int i = 0; i < senders.length; i++) {
            int words = 0;
            boolean inWord = false;
            for (char c : texts[i].toCharArray()) {
                if (c == ' ') {
                    inWord = false;
                } else if (!inWord) {
                    inWord = true;
                    words++;
                }
            }
            totals.merge(senders[i], words, Integer::sum);
        }
        List<String> ranked = new ArrayList<>(totals.keySet());
        ranked.sort((a, b) -> {
            int ta = totals.get(a), tb = totals.get(b);
            if (ta != tb) return Integer.compare(tb, ta);
            return a.compareTo(b);
        });
        return new ArrayList<>(ranked.subList(0, Math.min(k, ranked.size())));
    }
}
