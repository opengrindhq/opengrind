class Solution {
    public int findLongestUncommon(String[] strs) {
        int best = -1;
        for (int i = 0; i < strs.length; i++) {
            boolean uncommon = true;
            for (int j = 0; j < strs.length && uncommon; j++) {
                // An identical copy at another position also contains strs[i].
                if (i != j && isSubsequence(strs[i], strs[j])) {
                    uncommon = false;
                }
            }
            if (uncommon) {
                best = Math.max(best, strs[i].length());
            }
        }
        return best;
    }

    private boolean isSubsequence(String s, String t) {
        int i = 0;
        for (int j = 0; j < t.length() && i < s.length(); j++) {
            if (s.charAt(i) == t.charAt(j)) {
                i++;
            }
        }
        return i == s.length();
    }
}
