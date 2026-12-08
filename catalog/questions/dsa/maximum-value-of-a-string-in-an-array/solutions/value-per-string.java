class Solution {
    public int maximumValue(String[] strs) {
        int best = 0;
        for (String s : strs) {
            boolean digitsOnly = true;
            for (char c : s.toCharArray()) {
                if (c < '0' || c > '9') {
                    digitsOnly = false;
                    break;
                }
            }
            int value = digitsOnly ? Integer.parseInt(s) : s.length();
            best = Math.max(best, value);
        }
        return best;
    }
}
