class Solution {
    public String removeDuplicates(String s) {
        boolean[] seen = new boolean[26];
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            if (!seen[letter]) {
                seen[letter] = true;
                out.append(s.charAt(i));
            }
        }
        return out.toString();
    }
}
