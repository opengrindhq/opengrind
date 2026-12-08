class Solution {
    public int uniqueLetterString(String s) {
        // last[c][0] and last[c][1] hold the two most recent copies of letter c, newest first.
        long[][] last = new long[26][2];
        for (long[] pair : last) {
            pair[0] = -1;
            pair[1] = -1;
        }
        long running = 0, total = 0;
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'A';
            long p1 = last[c][0], p2 = last[c][1];
            running += (i - p1) - (p1 - p2);
            total += running;
            last[c][0] = i;
            last[c][1] = p1;
        }
        return (int) total;
    }
}
