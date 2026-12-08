class Solution {
    public boolean isIsomorphic(String s, String t) {
        // Stores the partner plus one, so zero means "not seen yet".
        int[] forward = new int[256];
        int[] backward = new int[256];
        for (int i = 0; i < s.length(); i++) {
            int a = s.charAt(i);
            int b = t.charAt(i);
            if (forward[a] != 0 && forward[a] != b + 1) return false;
            if (backward[b] != 0 && backward[b] != a + 1) return false;
            forward[a] = b + 1;
            backward[b] = a + 1;
        }
        return true;
    }
}
