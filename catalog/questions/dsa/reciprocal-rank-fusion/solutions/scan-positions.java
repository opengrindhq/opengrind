class Solution {
    public List<String> fuseRankings(List<List<String>> rankings, int k) {
        Set<String> docs = new LinkedHashSet<>();
        for (List<String> ranking : rankings) docs.addAll(ranking);
        Map<String, Double> scores = new HashMap<>();
        for (String doc : docs) {
            double total = 0.0;
            for (List<String> ranking : rankings) {
                double weight = 0.0; // a document missing from this list adds nothing
                int rank = ranking.indexOf(doc) + 1;
                if (rank > 0) weight = 1.0 / (k + rank);
                total += weight;
            }
            scores.put(doc, total);
        }
        List<String> ranked = new ArrayList<>(docs);
        ranked.sort((a, b) -> {
            int c = Double.compare(scores.get(b), scores.get(a));
            return c != 0 ? c : a.compareTo(b);
        });
        return ranked;
    }
}
