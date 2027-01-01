class Solution {
    public int minimumCost(String target, String[] words, int[] costs) {
        long inf = Long.MAX_VALUE / 4;
        int maxNodes = 1;
        for (String word : words) maxNodes += word.length();
        // Prefix tree of the words. cost[node] is the cheapest word ending exactly there, depth[node] its length.
        List<Map<Character, Integer>> children = new ArrayList<>();
        children.add(new HashMap<>());
        int[] parent = new int[maxNodes];
        char[] letter = new char[maxNodes];
        long[] cost = new long[maxNodes];
        Arrays.fill(cost, inf);
        int[] depth = new int[maxNodes];
        for (int w = 0; w < words.length; w++) {
            int node = 0;
            for (int p = 0; p < words[w].length(); p++) {
                char ch = words[w].charAt(p);
                if (!children.get(node).containsKey(ch)) {
                    int made = children.size();
                    children.get(node).put(ch, made);
                    children.add(new HashMap<>());
                    parent[made] = node;
                    letter[made] = ch;
                    depth[made] = depth[node] + 1;
                }
                node = children.get(node).get(ch);
            }
            cost[node] = Math.min(cost[node], costs[w]);
        }

        // Failure links: fail[node] is the longest proper suffix of the node's text that is also a node. out[node] is
        // the nearest node on its chain of links (itself included) that ends a word, or 0 if none.
        int[] fail = new int[children.size()];
        int[] out = new int[children.size()];
        List<Integer> queue = new ArrayList<>(children.get(0).values());
        for (int head = 0; head < queue.size(); head++) {
            int node = queue.get(head);
            if (parent[node] != 0) {
                int link = fail[parent[node]];
                while (link != 0 && !children.get(link).containsKey(letter[node])) link = fail[link];
                fail[node] = children.get(link).getOrDefault(letter[node], 0);
            }
            out[node] = cost[node] < inf ? node : out[fail[node]];
            queue.addAll(children.get(node).values());
        }

        int n = target.length();
        long[] best = new long[n + 1]; // best[i] is the cheapest cost of building the first i letters
        Arrays.fill(best, inf);
        best[0] = 0;
        int state = 0;
        for (int end = 1; end <= n; end++) {
            char ch = target.charAt(end - 1);
            while (state != 0 && !children.get(state).containsKey(ch)) state = fail[state];
            state = children.get(state).getOrDefault(ch, 0);
            // Every word ending here is on this chain, and no two have the same length.
            for (int match = out[state]; match != 0; match = out[fail[match]]) {
                int start = end - depth[match];
                long total = best[start] + cost[match];
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] >= inf ? -1 : (int) best[n];
    }
}
