class Solution {
    // The position of the smallest unused letter of one case, or -1 if there is none.
    private int smallestLeft(String s, boolean[] used, boolean wantLower) {
        int best = -1;
        for (int j = 0; j < s.length(); j++) {
            boolean isLower = s.charAt(j) >= 'a' && s.charAt(j) <= 'z';
            if (used[j] || isLower != wantLower) continue;
            if (best == -1 || s.charAt(j) < s.charAt(best)) best = j;
        }
        return best;
    }

    public String sortAlternating(String s) {
        boolean[] used = new boolean[s.length()];
        StringBuilder out = new StringBuilder();
        for (int place = 0; place < s.length(); place++) {
            boolean wantLower = place % 2 == 0;
            int wanted = smallestLeft(s, used, wantLower);
            // No letter of the wanted case is left, so take one of the other case.
            int pick = wanted != -1 ? wanted : smallestLeft(s, used, !wantLower);
            used[pick] = true;
            out.append(s.charAt(pick));
        }
        return out.toString();
    }
}
