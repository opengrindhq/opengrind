class Solution {
    public boolean isAnagram(String s, String t) {
        int[] tally = new int[26];
        for (int i = 0; i < s.length(); i++) {
            tally[s.charAt(i) - 'a']++;
        }
        for (int i = 0; i < t.length(); i++) {
            tally[t.charAt(i) - 'a']--;
        }
        for (int count : tally) {
            if (count != 0) {
                return false;
            }
        }
        return true;
    }
}
