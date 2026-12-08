class Solution {
    public String removeAllOccurrences(String s, char x) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c != x) sb.append(c);
        }
        return sb.toString();
    }
}
