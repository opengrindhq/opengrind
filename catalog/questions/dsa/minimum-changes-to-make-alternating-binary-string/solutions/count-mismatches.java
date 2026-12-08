class Solution {
    public int minOperations(String s) {
        int mismatches = 0;
        for (int i = 0; i < s.length(); i++) {
            char expected = i % 2 == 0 ? '0' : '1';
            if (s.charAt(i) != expected) mismatches++;
        }
        return Math.min(mismatches, s.length() - mismatches);
    }
}
