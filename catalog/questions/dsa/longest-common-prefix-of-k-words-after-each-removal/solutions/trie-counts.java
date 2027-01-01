class Solution {
    public int[] longestCommonPrefix(String[] words, int k) {
        int total = 1;
        for (String word : words) total += word.length();
        int[][] next = new int[total][26];
        for (int[] row : next) Arrays.fill(row, -1);
        int[] depth = new int[total];
        int[] count = new int[total];
        int nodes = 1;

        int[][] paths = new int[words.length][];
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            int[] path = new int[word.length() + 1];
            int node = 0;
            count[0]++;
            for (int t = 0; t < word.length(); t++) {
                int slot = word.charAt(t) - 'a';
                if (next[node][slot] == -1) {
                    next[node][slot] = nodes;
                    depth[nodes] = depth[node] + 1;
                    nodes++;
                }
                node = next[node][slot];
                count[node]++;
                path[t + 1] = node;
            }
            paths[w] = path;
        }

        // best[v]: the deepest node in v's subtree with at least k words, or -1.
        int[] best = new int[nodes];
        Arrays.fill(best, -1);
        for (int node = nodes - 1; node >= 0; node--) {
            if (count[node] >= k) best[node] = depth[node];
            for (int slot = 0; slot < 26; slot++) {
                int child = next[node][slot];
                if (child != -1) best[node] = Math.max(best[node], best[child]);
            }
        }

        int[] answer = new int[words.length];
        for (int w = 0; w < words.length; w++) {
            int[] path = paths[w];
            int onPath = 0;   // the longest prefix still shared by k words on the removed word's path
            int offPath = 0;  // the longest one in the branches that leave the path
            for (int t = 0; t < path.length; t++) {
                int node = path[t];
                int left = count[node] - 1;  // the removed word no longer passes through this node
                if (left >= k) onPath = Math.max(onPath, depth[node]);
                int following = t + 1 < path.length ? path[t + 1] : -1;
                for (int slot = 0; slot < 26; slot++) {
                    int child = next[node][slot];
                    if (child != -1 && child != following) offPath = Math.max(offPath, best[child]);
                }
            }
            answer[w] = Math.max(onPath, offPath);
        }
        return answer;
    }
}
