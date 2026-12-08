class Solution {
    public boolean makeEqual(String[] words) {
        int[] counts = new int[26];
        for (String w : words) {
            for (int i = 0; i < w.length(); i++) counts[w.charAt(i) - 'a']++;
        }
        int n = words.length;
        for (int c : counts) {
            if (c % n != 0) return false;
        }
        return true;
    }
}
