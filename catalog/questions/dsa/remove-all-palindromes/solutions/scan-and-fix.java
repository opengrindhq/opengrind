class Solution {
    public int minReplacements(String s) {
        StringBuilder out = new StringBuilder();
        int changes = 0;
        int n = s.length();
        for (int i = 0; i < n; i++) {
            char ch = s.charAt(i);
            int m = out.length();
            char prev1 = m >= 1 ? out.charAt(m - 1) : 0;
            char prev2 = m >= 2 ? out.charAt(m - 2) : 0;
            if (ch == prev1 || ch == prev2) {
                changes++;
                char next1 = i + 1 < n ? s.charAt(i + 1) : 0;
                char next2 = i + 2 < n ? s.charAt(i + 2) : 0;
                char pick = 'a';
                while (pick == prev1 || pick == prev2 || pick == next1 || pick == next2) pick++;
                ch = pick;
            }
            out.append(ch);
        }
        return changes;
    }
}
