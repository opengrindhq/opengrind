class Solution {
    public String makeGood(String s) {
        StringBuilder kept = new StringBuilder();
        for (char ch : s.toCharArray()) {
            int top = kept.length() - 1;
            if (top >= 0 && kept.charAt(top) != ch
                    && Character.toLowerCase(kept.charAt(top)) == Character.toLowerCase(ch)) {
                kept.deleteCharAt(top);
            } else {
                kept.append(ch);
            }
        }
        return kept.toString();
    }
}
