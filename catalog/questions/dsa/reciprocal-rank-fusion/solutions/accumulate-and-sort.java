class Solution {
    public List<String> fuseRankings(List<List<String>> rankings, int k) {
        Map<String, Double> scores = new HashMap<>();
        for (List<String> ranking : rankings) {
            int rank = 0;
            for (String doc : ranking) {
                rank++;
                double weight = 1.0 / (k + rank);
                double before = scores.getOrDefault(doc, 0.0);
                scores.put(doc, before + weight);
            }
        }
        List<String> ranked = new ArrayList<>(scores.keySet());
        ranked.sort((a, b) -> {
            int c = Double.compare(scores.get(b), scores.get(a));
            return c != 0 ? c : a.compareTo(b);
        });
        return ranked;
    }
}
