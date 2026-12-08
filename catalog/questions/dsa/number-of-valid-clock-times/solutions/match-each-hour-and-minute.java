class Solution {
    public int countTime(String time) {
        return countMatches(time.substring(0, 2), 24) * countMatches(time.substring(3, 5), 60);
    }

    private int countMatches(String pattern, int limit) {
        int total = 0;
        for (int value = 0; value < limit; value++) {
            char[] digits = {(char) ('0' + value / 10), (char) ('0' + value % 10)};
            boolean fits = true;
            for (int i = 0; i < 2; i++) {
                if (pattern.charAt(i) != '?' && pattern.charAt(i) != digits[i]) {
                    fits = false;
                }
            }
            if (fits) {
                total++;
            }
        }
        return total;
    }
}
