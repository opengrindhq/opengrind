class Solution {
    // Joins two strings, reusing as much of the left one as the right one can share.
    private static String joinStrings(String left, String right) {
        if (left.contains(right)) return left;
        for (int k = Math.min(left.length(), right.length()); k > 0; k--) {
            if (left.endsWith(right.substring(0, k))) return left + right.substring(k);
        }
        return left + right;
    }

    public String minimumString(String a, String b, String c) {
        String[][] orders = {{a, b, c}, {a, c, b}, {b, a, c}, {b, c, a}, {c, a, b}, {c, b, a}};
        String best = null;
        for (String[] order : orders) {
            String pair = joinStrings(order[0], order[1]);
            String candidate = joinStrings(pair, order[2]);
            if (best == null || candidate.length() < best.length()
                    || (candidate.length() == best.length() && candidate.compareTo(best) < 0)) {
                best = candidate;
            }
        }
        return best;
    }
}
