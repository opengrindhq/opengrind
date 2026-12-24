class Solution {
    public int numSimilarGroups(String[] strs) {
        int n = strs.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
        int groups = n;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                // Stop counting once a third difference shows up: such a pair is never friends.
                int differing = 0;
                for (int k = 0; k < strs[i].length() && differing <= 2; k++) {
                    if (strs[i].charAt(k) != strs[j].charAt(k)) differing++;
                }
                if (differing == 0 || differing == 2) {
                    int rootI = root(parent, i), rootJ = root(parent, j);
                    if (rootI != rootJ) {
                        parent[rootI] = rootJ;
                        groups--;
                    }
                }
            }
        }
        return groups;
    }

    private static int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];  // halve the path as we go
            x = parent[x];
        }
        return x;
    }
}
