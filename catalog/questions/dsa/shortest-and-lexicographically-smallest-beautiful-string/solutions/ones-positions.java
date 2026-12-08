class Solution {
    public String shortestBeautifulSubstring(String s, int k) {
        List<Integer> ones = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') ones.add(i);
        }
        String best = null;
        for (int t = 0; t + k - 1 < ones.size(); t++) {
            // The candidate runs from the first one of this window to its last one.
            String cand = s.substring(ones.get(t), ones.get(t + k - 1) + 1);
            if (best == null || cand.length() < best.length()
                    || (cand.length() == best.length() && cand.compareTo(best) < 0)) {
                best = cand;
            }
        }
        return best == null ? "" : best;
    }
}
