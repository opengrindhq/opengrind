class Solution {
    public List<Integer> topKRecommendations(List<List<Integer>> similar, int clicked, int k) {
        List<Integer> row = similar.get(clicked);
        return new ArrayList<>(row.subList(0, Math.min(k, row.size())));
    }
}
