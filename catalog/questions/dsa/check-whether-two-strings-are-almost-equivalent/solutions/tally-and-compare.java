class Solution {
    public boolean checkAlmostEquivalent(String word1, String word2) {
        int[] counts = new int[26];
        for (char ch : word1.toCharArray()) counts[ch - 'a']++;
        for (char ch : word2.toCharArray()) counts[ch - 'a']--;
        for (int c : counts) {
            if (Math.abs(c) > 3) return false;
        }
        return true;
    }
}
