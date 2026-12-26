class Solution {
    public String secondMostFrequent(String[] words) {
        Map<String, Integer> counts = new HashMap<>();
        for (String word : words) counts.merge(word, 1, Integer::sum);
        if (counts.size() < 2) return "";
        // The distinct words, highest count first.
        List<String> ranked = new ArrayList<>(counts.keySet());
        ranked.sort((a, b) -> counts.get(b) - counts.get(a));
        return ranked.get(1);
    }
}
