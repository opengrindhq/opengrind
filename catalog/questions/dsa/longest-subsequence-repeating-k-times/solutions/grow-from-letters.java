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
        while (!level.isEmpty()) {
            // A string that repeats k times has a prefix that does too, so only survivors get extended.
            List<String> survivors = new ArrayList<>();
            for (String seq : level) {
                for (int i = 0; i < letters.length(); i++) {
                    String cand = seq + letters.charAt(i);
                    String wanted = cand.repeat(k);
                    List<Integer> spots = earliestSpots(s, wanted);
                    boolean fits = spots.size() == wanted.length();
                    if (fits) {
                        survivors.add(cand);
                    }
                }
            }
            for (String kept : survivors) {
                if (kept.length() > best.length() || (kept.length() == best.length() && kept.compareTo(best) > 0)) {
                    best = kept;
                }
            }
            level = survivors;
        }
        return best;
    }

    // Where each letter of wanted is found in s, always the earliest one left. Stops at the first letter not found.
    private List<Integer> earliestSpots(String s, String wanted) {
        List<Integer> spots = new ArrayList<>();
        int spot = -1;
        for (int i = 0; i < wanted.length(); i++) {
            spot = s.indexOf(wanted.charAt(i), spot + 1);
            if (spot < 0) {
                break;
            }
            spots.add(spot);
        }
        return spots;
    }
}
