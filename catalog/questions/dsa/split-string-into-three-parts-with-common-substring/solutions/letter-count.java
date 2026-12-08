class Solution {
    public boolean canSplit(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) {
            if (++counts[ch - 'a'] >= 3) return true;
        }
        return false;
    }
}
