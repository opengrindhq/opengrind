class Solution {
    public String shortestBeautifulSubstring(String s, int k) {
        int n = s.length();
        String best = "";
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                String cand = s.substring(start, end + 1);
                int count = 0;
                for (char ch : cand.toCharArray()) {
                    if (ch == '1') count++;
                }
                // Only a substring with exactly k ones counts.
                if (count != k) continue;
                int size = cand.length();
                if (best.isEmpty() || size < best.length()
                        || (size == best.length() && cand.compareTo(best) < 0)) {
                    best = cand;
                }
            }
        }
        return best;
    }
}
