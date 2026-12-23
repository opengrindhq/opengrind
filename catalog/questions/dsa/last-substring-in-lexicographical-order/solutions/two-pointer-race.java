class Solution {
    public String lastSubstring(String s) {
        int n = s.length();
        // i is the best start so far, j is the challenger, and k is how many letters from them have matched.
        int i = 0, j = 1, k = 0;
        while (j + k < n) {
            int p = i + k, q = j + k;
            if (s.charAt(p) == s.charAt(q)) {
                k++;
                continue;
            }
            if (s.charAt(p) < s.charAt(q)) {
                // Starts i to p are beaten. Land past them, and never on a start before j: those are out already.
                i = Math.max(p + 1, j);
            } else {
                // Starts j to q are beaten.
                j = q + 1;
            }
            if (i == j) j++;
            k = 0;
        }
        return s.substring(i);
    }
}
