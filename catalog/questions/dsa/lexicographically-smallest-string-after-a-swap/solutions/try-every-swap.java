class Solution {
    public String getSmallestString(String s) {
        String best = s;
        for (int i = 0; i + 1 < s.length(); i++) {
            char left = s.charAt(i), right = s.charAt(i + 1);
            boolean sameParity = (left - right) % 2 == 0;
            String candidate = s;
            if (sameParity) {
                candidate = s.substring(0, i) + right + left + s.substring(i + 2);
            }
            if (candidate.compareTo(best) < 0) {
                best = candidate;
            }
        }
        return best;
    }
}
