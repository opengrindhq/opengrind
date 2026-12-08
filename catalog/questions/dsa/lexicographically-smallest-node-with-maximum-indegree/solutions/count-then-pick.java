class Solution {
    public String smallestMaxIndegreeNode(String[][] edges) {
        Map<String, Integer> count = new HashMap<>();
        for (String[] e : edges) count.merge(e[1], 1, Integer::sum);
        int top = 0;
        for (int c : count.values()) top = Math.max(top, c);
        String best = null;
        for (Map.Entry<String, Integer> en : count.entrySet()) {
            if (en.getValue() == top && (best == null || en.getKey().compareTo(best) < 0)) {
                best = en.getKey();
            }
        }
        return best;
    }
}
