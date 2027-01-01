class Solution {
    public boolean isIsogram(String text) {
        String lower = text.toLowerCase();
        int n = lower.length();
        for (int i = 0; i < n; i++) {
            if (lower.charAt(i) < 'a' || lower.charAt(i) > 'z') continue;
            for (int j = i + 1; j < n; j++) {
                if (lower.charAt(i) == lower.charAt(j)) return false;
            }
        }
        return true;
    }
}
