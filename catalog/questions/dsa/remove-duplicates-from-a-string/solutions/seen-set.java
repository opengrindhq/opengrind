class Solution {
    public String removeDuplicates(String s) {
        boolean[] seen = new boolean[26];
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            int letter = ch - 'a';
            if (!seen[letter]) {
                seen[letter] = true;
                out.append(ch);
            }
        }
        return out.toString();
    }
}
