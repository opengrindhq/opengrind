class Solution {
    public String shortestBeautifulSubstring(String s, int k) {
        List<Integer> ones = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') ones.add(i);
        }
        String best = "";
        for (int t = 0; t + k - 1 < ones.size(); t++) {
            // The candidate runs from the first one of this group to its last one.
            int first = ones.get(t);
            int last = ones.get(t + k - 1);
            String cand = s.substring(first, last + 1);
            int size = cand.length();
            if (best.isEmpty() || size < best.length()
                    || (size == best.length() && cand.compareTo(best) < 0)) {
                best = cand;
            }
        }
        return best;
    }
}
