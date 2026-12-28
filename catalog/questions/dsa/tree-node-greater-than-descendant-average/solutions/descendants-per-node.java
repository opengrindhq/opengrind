class Solution {
    public String isStable(int[] values, int[] parent) {
        int n = values.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 0; i < n; i++) {
            if (parent[i] != -1) children.get(parent[i]).add(i);
        }

        for (int u = 0; u < n; u++) {
            // Walk everything below u: the list grows as each node adds its children.
            List<Integer> below = new ArrayList<>(children.get(u));
            long total = 0;
            for (int k = 0; k < below.size(); k++) {
                int v = below.get(k);
                total += values[v];
                below.addAll(children.get(v));
            }
            long count = below.size();
            long scaled = values[u] * count; // compared with the total, so nothing is divided
            if (count > 0 && scaled <= total) return "UNSTABLE";
        }
        return "STABLE";
    }
}
