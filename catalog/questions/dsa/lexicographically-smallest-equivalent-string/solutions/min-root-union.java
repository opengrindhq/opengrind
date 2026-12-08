class Solution {
    private int[] parent = new int[26];

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public String smallestEquivalentString(String s1, String s2, String baseStr) {
        for (int i = 0; i < 26; i++) parent[i] = i;
        for (int i = 0; i < s1.length(); i++) {
            int ra = find(s1.charAt(i) - 'a');
            int rb = find(s2.charAt(i) - 'a');
            // The smaller letter always becomes the root, so each root is the smallest letter of its group.
            if (ra < rb) parent[rb] = ra;
            else parent[ra] = rb;
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < baseStr.length(); i++) {
            out.append((char) ('a' + find(baseStr.charAt(i) - 'a')));
        }
        return out.toString();
    }
}
