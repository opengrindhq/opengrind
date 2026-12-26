class Solution {
    public String findLatestTime(String s) {
        for (int minutes = 11 * 60 + 59; minutes >= 0; minutes--) {
            String candidate = String.format("%02d:%02d", minutes / 60, minutes % 60);
            boolean matches = true;
            for (int i = 0; i < 5; i++) {
                if (s.charAt(i) != '?' && s.charAt(i) != candidate.charAt(i)) {
                    matches = false;
                }
            }
            if (matches) {
                return candidate;
            }
        }
        return "";
    }
}
