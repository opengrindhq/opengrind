class Solution {
    public String removeConsecutiveDuplicates(String s) {
        StringBuilder kept = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (kept.length() == 0 || kept.charAt(kept.length() - 1) != ch) {
                kept.append(ch);
            }
        }
        return kept.toString();
    }
}
