class Solution {
    public int firstUniqChar(String s) {
        int[] counts = new int[26];  // one slot for each letter, a to z
        for (int i = 0; i < s.length(); i++) {
            int slot = s.charAt(i) - 'a';
            counts[slot]++;
        }
        for (int i = 0; i < s.length(); i++) {
            int slot = s.charAt(i) - 'a';
            if (counts[slot] == 1) {
                return i;  // the first position whose letter is there once
            }
        }
        return -1;
    }
}
