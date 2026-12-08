class Solution {
    public String repeatLimitedString(String s, int repeatLimit) {
        int[] count = new int[26];
        for (char ch : s.toCharArray()) count[ch - 'a']++;
        StringBuilder out = new StringBuilder();
        int big = 25;
        while (big >= 0) {
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Write the largest letter that is left, up to the limit.
            int take = Math.min(count[big], repeatLimit);
            for (int i = 0; i < take; i++) out.append((char) ('a' + big));
            count[big] -= take;
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Copies are left, so one smaller letter must break the run.
            int small = big - 1;
            while (small >= 0 && count[small] == 0) small--;
            if (small < 0) break;
            out.append((char) ('a' + small));
            count[small]--;
        }
        return out.toString();
    }
}
