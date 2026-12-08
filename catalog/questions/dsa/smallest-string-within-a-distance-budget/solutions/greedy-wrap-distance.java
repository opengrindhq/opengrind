class Solution {
    public String getSmallestString(String s, int k) {
        char[] out = s.toCharArray();
        for (int i = 0; i < out.length; i++) {
            int c = out[i] - 'a';
            // The cheaper way to reach 'a' from this letter, going round the loop the shorter way.
            int cost = Math.min(c, 26 - c);
            if (cost <= k) {
                out[i] = 'a';
                k -= cost;
            } else {
                // Too dear to reach 'a', so move down the alphabet by all the budget left.
                out[i] = (char) ('a' + c - k);
                k = 0;
            }
        }
        return new String(out);
    }
}
