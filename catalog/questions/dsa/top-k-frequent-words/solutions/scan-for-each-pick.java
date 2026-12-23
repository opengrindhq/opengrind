class Solution {
    public List<String> topKFrequent(String[] words, int k) {
        Map<String, Integer> counts = new HashMap<>();
        for (String word : words) counts.merge(word, 1, Integer::sum);
        List<String> chosen = new ArrayList<>();
        Set<String> taken = new HashSet<>();
        for (int i = 0; i < k; i++) {
            String best = null;
            for (String word : counts.keySet()) {
                if (taken.contains(word)) continue;
                if (best == null || counts.get(word) > counts.get(best)
                        || (counts.get(word).equals(counts.get(best)) && word.compareTo(best) < 0)) {
                    best = word;
                }
            }
            chosen.add(best);
            taken.add(best);
        }
        return chosen;
    }
}
