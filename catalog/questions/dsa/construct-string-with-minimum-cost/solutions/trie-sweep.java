class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    private static class Node {
        Map<Character, Node> children = new HashMap<>();
        long cost = INF; // the cheapest word ending here, or INF if none does
    }

    public int minimumCost(String target, String[] words, int[] costs) {
        Node root = new Node();
        for (int w = 0; w < words.length; w++) {
            Node node = root;
            for (char letter : words[w].toCharArray()) {
                node = node.children.computeIfAbsent(letter, k -> new Node());
            }
            node.cost = Math.min(node.cost, costs[w]);
        }

        int n = target.length();
        long[] best = new long[n + 1]; // best[i] is the cheapest cost of building the first i letters
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == INF) continue;
            Node node = root;
            for (int end = start + 1; end <= n; end++) {
                node = node.children.get(target.charAt(end - 1));
                if (node == null) break;
                long total = best[start] + node.cost;
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] == INF ? -1 : (int) best[n];
    }
}
