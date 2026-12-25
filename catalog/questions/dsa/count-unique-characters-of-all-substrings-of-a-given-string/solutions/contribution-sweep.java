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
            // Starts after p1: the new copy is alone. Starts after p2, up to p1: the copy at p1 was alone and no longer is.
            long gained = i - p1, lost = p1 - p2;
            running += gained - lost;
            total += running;
            last[c][0] = i;
            last[c][1] = p1;
        }
        return (int) total;
    }
}
