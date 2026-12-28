class Solution {
    public int secondsToRemoveOccurrences(String s) {
        int seconds = 0, zeros = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '0') {
                zeros++;
            } else if (zeros > 0) {
                int behind = seconds + 1;  // one second after the 1 ahead, at the earliest
                seconds = Math.max(behind, zeros);
            }
        }
        return seconds;
    }
}
