class Solution {
    public String repeatLimitedString(String s, int repeatLimit) {
        int[] count = new int[26];
        for (char ch : s.toCharArray()) count[ch - 'a']++;
        StringBuilder out = new StringBuilder();
        int big = 25;
        int last = -1;  // the letter just written, none so far
        while (big >= 0) {
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Write the largest letter that is left, up to the limit.
            int take = Math.min(count[big], repeatLimit);
            for (int i = 0; i < take; i++) out.append((char) ('a' + big));
            count[big] -= take;
            last = big;
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Copies are left, so the largest other letter goes in between as a break letter.
            int small = big - 1;
            while (small >= 0 && count[small] == 0) small--;
            if (small < 0) break;
            out.append((char) ('a' + small));
            count[small]--;
            last = small;
        }
        return out.toString();
    }
}
