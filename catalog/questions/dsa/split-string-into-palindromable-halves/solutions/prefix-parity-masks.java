class Solution {
    public boolean canSplit(String s) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            total ^= 1 << (ch - 'a');
        }
        int prefix = 0;
        for (int cut = 1; cut < s.length(); cut++) {
            char moved = s.charAt(cut - 1);
            prefix ^= 1 << (moved - 'a');
            int suffix = total ^ prefix;
            int leftOdd = Integer.bitCount(prefix);
            int rightOdd = Integer.bitCount(suffix);
            if (leftOdd <= 2 && rightOdd <= 2) return true;
        }
        return false;
    }
}
