class Solution {
    public String longestSubsequenceRepeatedK(String s, int k) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        StringBuilder letters = new StringBuilder();
        for (int c = 0; c < 26; c++) {
            if (counts[c] >= k) {
                letters.append((char) ('a' + c));
            }
        }
        String best = "";
        List<String> level = new ArrayList<>();
        level.add("");
        while (!level.isEmpty()) {
            List<String> survivors = new ArrayList<>();
            for (String seq : level) {
                for (int i = 0; i < letters.length(); i++) {
                    String cand = seq + letters.charAt(i);
                    if (repeats(s, cand, k)) {
                        survivors.add(cand);
                    }
                }
            }
            for (String cand : survivors) {
                if (cand.length() > best.length() || (cand.length() == best.length() && cand.compareTo(best) > 0)) {
                    best = cand;
                }
            }
            level = survivors;
        }
        return best;
    }

    private boolean repeats(String s, String seq, int k) {
        int pos = 0;
        for (int r = 0; r < k; r++) {
            for (int i = 0; i < seq.length(); i++) {
                pos = s.indexOf(seq.charAt(i), pos);
                if (pos < 0) {
                    return false;
                }
                pos++;
            }
        }
        return true;
    }
}
