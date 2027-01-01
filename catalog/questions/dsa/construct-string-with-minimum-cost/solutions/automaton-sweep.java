class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    private static class Node {
        Map<Character, Node> children = new HashMap<>();
        int depth; // how many letters are on the path to this node
        long cost = INF; // the cheapest word ending here, or INF if none does
        Node fail; // the node for the longest proper suffix of this node's letters
        Node out; // the first node where a word ends: this one, or the nearest along the links

        Node(int depth) {
            this.depth = depth;
        }
    }

    public int minimumCost(String target, String[] words, int[] costs) {
        Node root = new Node(0);
        for (int w = 0; w < words.length; w++) {
            Node node = root;
            for (char letter : words[w].toCharArray()) {
                if (!node.children.containsKey(letter)) node.children.put(letter, new Node(node.depth + 1));
                node = node.children.get(letter);
            }
            node.cost = Math.min(node.cost, costs[w]);
        }

        // Breadth first, so a node's link is ready before its children need it.
        List<Node> queue = new ArrayList<>();
        queue.add(root);
        for (int head = 0; head < queue.size(); head++) {
            Node node = queue.get(head);
            for (Map.Entry<Character, Node> branch : node.children.entrySet()) {
                char letter = branch.getKey();
                Node child = branch.getValue();
                Node link = node.fail;
                while (link != null && !link.children.containsKey(letter)) link = link.fail;
                child.fail = link == null ? root : link.children.get(letter);
                child.out = child.cost < INF ? child : child.fail.out;
                queue.add(child);
            }
        }

        int n = target.length();
        long[] best = new long[n + 1]; // best[i] is the cheapest cost of building the first i letters
        Arrays.fill(best, INF);
        best[0] = 0;
        Node state = root;
        for (int end = 1; end <= n; end++) {
            char ch = target.charAt(end - 1);
            while (state != root && !state.children.containsKey(ch)) state = state.fail;
            state = state.children.getOrDefault(ch, root);
            // Every word ending here is on this chain, and no two have the same length.
            for (Node match = state.out; match != null; match = match.fail.out) {
                int start = end - match.depth;
                long total = best[start] + match.cost;
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] >= INF ? -1 : (int) best[n];
    }
}
