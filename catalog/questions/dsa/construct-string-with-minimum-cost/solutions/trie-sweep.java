class Solution {
    public int minimumCost(String target, String[] words, int[] costs) {
        long inf = Long.MAX_VALUE / 4;
        // Prefix tree of the words. Node 0 is the root; cost holds the cheapest word ending at each node, or inf.
        List<Map<Character, Integer>> children = new ArrayList<>();
        List<Long> cost = new ArrayList<>();
        children.add(new HashMap<>());
        cost.add(inf);
        for (int w = 0; w < words.length; w++) {
            int node = 0;
            for (int p = 0; p < words[w].length(); p++) {
                char ch = words[w].charAt(p);
                if (!children.get(node).containsKey(ch)) {
                    children.get(node).put(ch, children.size());
                    children.add(new HashMap<>());
                    cost.add(inf);
                }
                node = children.get(node).get(ch);
            }
            cost.set(node, Math.min(cost.get(node), (long) costs[w]));
        }

        int n = target.length();
        long[] best = new long[n + 1]; // best[i] is the cheapest cost of building the first i letters
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == inf) continue;
            int node = 0;
            for (int end = start + 1; end <= n; end++) {
                Integer next = children.get(node).get(target.charAt(end - 1));
                if (next == null) break;
                node = next;
                long total = best[start] + cost.get(node);
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] == inf ? -1 : (int) best[n];
    }
}
