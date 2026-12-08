class Solution {
    public boolean canSplit(String s) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            total ^= 1 << (s.charAt(i) - 'a');
        }
        int prefix = 0;
        for (int cut = 1; cut < s.length(); cut++) {
            prefix ^= 1 << (s.charAt(cut - 1) - 'a');
            int suffix = total ^ prefix;
            if (Integer.bitCount(prefix) <= 2 && Integer.bitCount(suffix) <= 2) {
                return true;
            }
        }
        return false;
    }
}
