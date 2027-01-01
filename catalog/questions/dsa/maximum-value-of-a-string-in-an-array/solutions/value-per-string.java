class Solution {
    public int maximumValue(String[] strs) {
        int best = 0;
        for (String s : strs) {
            int value = 0;
            for (char c : s.toCharArray()) {
                if (c < '0' || c > '9') {
                    value = s.length(); // a letter: the length rule, whatever came before
                    break;
                }
                value = value * 10 + (c - '0');
            }
            best = Math.max(best, value);
        }
        return best;
    }
}
