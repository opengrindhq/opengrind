class Solution {
    public int countTexts(String pressedKeys) {
        final long MOD = 1000000007L;
        int n = pressedKeys.length();
        long answer = 1;
        int i = 0;
        while (i < n) {
            // One run of the same key. Runs of different keys never share a letter, so their counts multiply.
            int j = i;
            while (j < n && pressedKeys.charAt(j) == pressedKeys.charAt(i)) j++;
            char key = pressedKeys.charAt(i);
            int longest = (key == '7' || key == '9') ? 4 : 3;
            int run = j - i;
            // ways[t]: the ways to spell the first t presses of this run as whole letters.
            long[] ways = new long[run + 1];
            ways[0] = 1;
            for (int t = 1; t <= run; t++) {
                for (int length = 1; length <= Math.min(longest, t); length++) {
                    ways[t] += ways[t - length];
                }
                ways[t] %= MOD;
            }
            answer = answer * ways[run] % MOD;
            i = j;
        }
        return (int) answer;
    }
}
