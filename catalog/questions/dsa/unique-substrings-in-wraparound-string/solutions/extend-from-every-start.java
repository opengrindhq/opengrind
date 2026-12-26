class Solution {
    public int findSubstringInWraparoundString(String s) {
        int n = s.length();
        // seen[c][k]: a valid piece of length k ending with letter c has been found.
        boolean[][] seen = new boolean[26][n + 1];
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                char ch = s.charAt(end);
                boolean follows = true;
                if (end > start) {
                    char before = s.charAt(end - 1);
                    follows = (ch - before + 26) % 26 == 1;
                }
                if (!follows) {
                    break;
                }
                int letter = ch - 'a';
                int length = end - start + 1;
                boolean found = seen[letter][length];
                if (!found) {
                    seen[letter][length] = true;
                    total++;
                }
            }
        }
        return total;
    }
}
