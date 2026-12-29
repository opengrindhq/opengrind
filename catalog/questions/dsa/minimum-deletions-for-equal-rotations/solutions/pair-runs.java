class Solution {
    public int minDeletions(String s) {
        int n = s.length();
        int[] count = new int[10];
        for (int i = 0; i < n; i++) count[s.charAt(i) - '0']++;
        String digits = "";
        int best = 0; // one digit, repeated
        for (int d = 0; d < 10; d++) {
            if (count[d] > 0) digits += d;
            best = Math.max(best, count[d]);
        }
        for (int a = 0; a < digits.length(); a++) {
            for (int b = a + 1; b < digits.length(); b++) {
                char x = digits.charAt(a);
                char y = digits.charAt(b);
                int turns = 0;
                char last = 0;
                for (int i = 0; i < n; i++) {
                    char c = s.charAt(i);
                    if (c != x && c != y) continue;
                    if (c != last) { // the other digit: it takes its turn
                        turns++;
                        last = c;
                    }
                }
                int even = turns - turns % 2; // an odd length fails, so drop one
                best = Math.max(best, even);
            }
        }
        int fewest = n - best;
        return fewest;
    }
}
