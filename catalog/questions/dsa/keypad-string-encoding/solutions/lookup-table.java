class Solution {
    public String encodeKeypad(String s) {
        String[] groups = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        int[] digitOf = new int[26];
        int[] pressOf = new int[26];
        for (int g = 0; g < groups.length; g++) {
            for (int p = 0; p < groups[g].length(); p++) {
                int c = groups[g].charAt(p) - 'a';
                digitOf[c] = g + 2;
                pressOf[c] = p + 1;
            }
        }
        StringBuilder out = new StringBuilder();
        int previous = -1;
        for (char ch : s.toCharArray()) {
            if (ch == ' ') continue;
            int c = ch - 'a';
            if (digitOf[c] == previous) out.append('#');
            for (int k = 0; k < pressOf[c]; k++) out.append((char) ('0' + digitOf[c]));
            previous = digitOf[c];
        }
        return out.toString();
    }
}
