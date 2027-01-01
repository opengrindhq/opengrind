class Solution {
    private int findRoot(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public boolean canFormCircle(String[] words) {
        int[] outDeg = new int[26], inDeg = new int[26], parent = new int[26];
        boolean[] used = new boolean[26];
        for (int i = 0; i < 26; i++) parent[i] = i;
        for (String w : words) {
            int a = w.charAt(0) - 'a', b = w.charAt(w.length() - 1) - 'a';
            outDeg[a]++;
            inDeg[b]++;
            used[a] = true;
            used[b] = true;
            int rootA = findRoot(parent, a), rootB = findRoot(parent, b);
            parent[rootA] = rootB;  // no change when they are already one group
        }
        for (int c = 0; c < 26; c++)
            if (outDeg[c] != inDeg[c]) return false;
        int root = -1;
        for (int c = 0; c < 26; c++) {
            if (!used[c]) continue;
            int r = findRoot(parent, c);
            if (root == -1) root = r;
            else if (r != root) return false;
        }
        return true;
    }
}
