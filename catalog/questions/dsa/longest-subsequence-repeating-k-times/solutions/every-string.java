class Solution {
    public String longestSubsequenceRepeatedK(String s, int k) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        // Only letters that appear at least k times can be part of an answer.
        StringBuilder letters = new StringBuilder();
        for (int c = 0; c < 26; c++) {
            if (counts[c] >= k) {
                letters.append((char) ('a' + c));
            }
        }
        String best = "";
        List<String> level = new ArrayList<>();
        level.add("");
        // An answer of this length uses length * k letters of s.
        for (int length = 1; length <= s.length() / k; length++) {
            List<String> longer = new ArrayList<>();
            for (String seq : level) {
                for (int i = 0; i < letters.length(); i++) {
                    String cand = seq + letters.charAt(i);
                    longer.add(cand);
                    boolean fits = isSubsequence(cand.repeat(k), s);
                    if (fits && (cand.length() > best.length() || cand.compareTo(best) > 0)) {
                        best = cand;
                    }
                }
            }
            level = longer;
        }
        return best;
    }

    // Whether the letters of wanted are all in s, in order. Each one is looked for only after the one before it.
    private boolean isSubsequence(String wanted, String s) {
        int found = 0;
        for (int i = 0; i < s.length() && found < wanted.length(); i++) {
            if (s.charAt(i) == wanted.charAt(found)) {
                found++;
            }
        }
        return found == wanted.length();
    }
}
