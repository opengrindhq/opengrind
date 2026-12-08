class Solution {
    public int minLength(String s) {
        StringBuilder kept = new StringBuilder();
        for (char ch : s.toCharArray()) {
            int n = kept.length();
            boolean pairsWithTop = n > 0
                && ((kept.charAt(n - 1) == 'A' && ch == 'B') || (kept.charAt(n - 1) == 'C' && ch == 'D'));
            if (pairsWithTop) {
                kept.deleteCharAt(n - 1);
            } else {
                kept.append(ch);
            }
        }
        return kept.length();
    }
}
