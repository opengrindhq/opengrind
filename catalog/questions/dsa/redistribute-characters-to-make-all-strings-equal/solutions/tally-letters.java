class Solution {
    public boolean makeEqual(String[] words) {
        int n = words.length;
        int[] counts = new int[26];
        for (String word : words) {
            for (char letter : word.toCharArray()) counts[letter - 'a']++;
        }
        for (int count : counts) {
            int leftOver = count % n; // copies left over after giving every word the same number
            if (leftOver != 0) return false;
        }
        return true;
    }
}
