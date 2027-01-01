class Solution {
    public String maxValue(String n, int x) {
        char digit = (char) ('0' + x);
        boolean negative = n.charAt(0) == '-';
        int start = negative ? 1 : 0;
        String best = "";
        for (int i = start; i <= n.length(); i++) {
            String candidate = n.substring(0, i) + digit + n.substring(i);
            // Every candidate has the same length, so comparing them as text compares their sizes.
            boolean better = negative ? candidate.compareTo(best) < 0 : candidate.compareTo(best) > 0;
            if (best.isEmpty() || better) {
                best = candidate;
            }
        }
        return best;
    }
}
