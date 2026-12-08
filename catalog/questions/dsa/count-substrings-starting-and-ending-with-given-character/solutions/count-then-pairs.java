class Solution {
    public long countSubstrings(String s, char c) {
        long k = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == c) k++;
        }
        return k * (k + 1) / 2;
    }
}
