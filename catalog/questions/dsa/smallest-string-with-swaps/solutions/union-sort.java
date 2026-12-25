class Solution {
    private static int findRoot(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public String smallestStringWithSwaps(String s, int[][] pairs) {
        int n = s.length();
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int[] p : pairs) {
            int a = p[0], b = p[1];
            int ra = findRoot(parent, a), rb = findRoot(parent, b);
            if (ra != rb) parent[ra] = rb;
        }
        Map<Integer, List<Integer>> groups = new HashMap<>();
        for (int i = 0; i < n; i++) {
            groups.computeIfAbsent(findRoot(parent, i), key -> new ArrayList<>()).add(i);
        }
        char[] out = s.toCharArray();
        for (List<Integer> positions : groups.values()) {
            char[] letters = new char[positions.size()];
            for (int k = 0; k < letters.length; k++) letters[k] = s.charAt(positions.get(k));
            Arrays.sort(letters);
            for (int k = 0; k < letters.length; k++) out[positions.get(k)] = letters[k];
        }
        return new String(out);
    }
}
