class Solution {
    public String removeStars(String s) {
        StringBuilder kept = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (ch == '*') {
                kept.deleteCharAt(kept.length() - 1);
            } else {
                kept.append(ch);
            }
        }
        return kept.toString();
    }
}
