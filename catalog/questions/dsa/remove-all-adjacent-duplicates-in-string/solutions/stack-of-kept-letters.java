class Solution {
    public String removeDuplicates(String s) {
        StringBuilder kept = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            // Only the last kept letter can sit next to ch, so it is the only one to check.
            if (kept.length() > 0 && kept.charAt(kept.length() - 1) == ch) {
                kept.deleteCharAt(kept.length() - 1);
            } else {
                kept.append(ch);
            }
        }
        return kept.toString();
    }
}
