class Solution {
    public int maxConsecutiveOnes(String s, int k) {
        int n = s.length();
        int best = 0;
        for (int start = 0; start + k <= n; start++) {
            char[] edited = s.toCharArray();
            for (int i = start; i < start + k; i++) edited[i] = '1';
            int longest = 0, ones = 0;
            for (char c : edited) {
                ones = c == '1' ? ones + 1 : 0;
                longest = Math.max(longest, ones);
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
