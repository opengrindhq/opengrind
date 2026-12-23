class Solution {
    public List<String> topKFrequent(String[] words, int k) {
        Map<String, Integer> counts = new TreeMap<>();
        for (String word : words) counts.merge(word, 1, Integer::sum);
        List<String> ranked = new ArrayList<>(counts.keySet());
        // Higher count first, then alphabetical order.
        ranked.sort((a, b) -> counts.get(a).equals(counts.get(b))
                ? a.compareTo(b)
                : counts.get(b).compareTo(counts.get(a)));
        List<String> chosen = new ArrayList<>(ranked.subList(0, k));
        return chosen;
    }
}
