class Solution {
    public String lastSubstring(String s) {
        int best = 0;
        for (int i = 1; i < s.length(); i++) {
            String tail = s.substring(i), kept = s.substring(best);
            if (tail.compareTo(kept) > 0) best = i;
        }
        return s.substring(best);
    }
}
