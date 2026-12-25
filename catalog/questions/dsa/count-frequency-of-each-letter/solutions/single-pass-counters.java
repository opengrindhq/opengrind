class Solution {
    public int[] letterFrequencies(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            int slot = s.charAt(i) - 'a';
            counts[slot]++;
        }
        return counts;
    }
}
