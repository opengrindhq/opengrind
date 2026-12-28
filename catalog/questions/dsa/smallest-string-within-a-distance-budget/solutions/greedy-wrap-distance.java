class Solution {
    public String getSmallestString(String s, int k) {
        char[] out = s.toCharArray();
        for (int i = 0; i < out.length; i++) {
            int down = out[i] - 'a'; // steps to 'a' back through the alphabet
            int up = 26 - down; // steps to 'a' forward, past 'z'
            int cost = Math.min(down, up);
            if (cost <= k) {
                out[i] = 'a';
                k -= cost;
            } else {
                // 'a' is out of reach both ways, so go back by all the budget left.
                int lowest = down - k;
                out[i] = (char) ('a' + lowest);
                k = 0;
            }
        }
        return new String(out);
    }
}
