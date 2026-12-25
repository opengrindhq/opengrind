class Solution {
    public boolean checkAlmostEquivalent(String word1, String word2) {
        int[] counts = new int[26];
        for (char ch : word1.toCharArray()) {
            int slot = ch - 'a';
            counts[slot]++;
        }
        for (char ch : word2.toCharArray()) {
            int slot = ch - 'a';
            counts[slot]--;
        }
        for (int c : counts) {
            if (Math.abs(c) > 3) return false;
        }
        return true;
    }
}
