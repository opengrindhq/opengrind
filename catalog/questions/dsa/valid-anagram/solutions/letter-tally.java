class Solution {
    public boolean isAnagram(String s, String t) {
        int[] tally = new int[26]; // one slot for each letter, a to z
        for (char letter : s.toCharArray()) {
            int slot = letter - 'a';
            tally[slot]++; // s has one more of this letter
        }
        for (char letter : t.toCharArray()) {
            int slot = letter - 'a';
            tally[slot]--; // t takes one of this letter back
        }
        for (int count : tally) {
            if (count != 0) {
                return false;
            }
        }
        return true;
    }
}
