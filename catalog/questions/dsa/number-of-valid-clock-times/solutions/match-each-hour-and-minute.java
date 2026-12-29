class Solution {
    public int countTime(String time) {
        int hours = countMatches(time.substring(0, 2), 24);
        int minutes = countMatches(time.substring(3, 5), 60);
        int answer = hours * minutes;
        return answer;
    }

    private int countMatches(String pattern, int limit) {
        int total = 0;
        for (int value = 0; value < limit; value++) {
            int tens = value / 10;
            int ones = value % 10;
            boolean tensFit = pattern.charAt(0) == '?' || pattern.charAt(0) - '0' == tens;
            boolean onesFit = pattern.charAt(1) == '?' || pattern.charAt(1) - '0' == ones;
            if (tensFit && onesFit) {
                total++;
            }
        }
        return total;
    }
}
