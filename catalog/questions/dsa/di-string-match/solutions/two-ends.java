class Solution {
    public int[] diStringMatch(String s) {
        int lo = 0, hi = s.length();
        int[] perm = new int[s.length() + 1];
        for (int i = 0; i < s.length(); i++) {
            perm[i] = s.charAt(i) == 'I' ? lo++ : hi--;
        }
        perm[s.length()] = lo;
        return perm;
    }
}
