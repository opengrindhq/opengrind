class Solution {
    public String removeAllOccurrences(String s, char x) {
        StringBuilder kept = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch != x) kept.append(ch);
        }
        return kept.toString();
    }
}
