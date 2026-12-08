class Solution {
    public String secondHighestNonRepeated(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) {
            counts[ch - 'a']++;
        }
        int found = 0;
        for (int i = 25; i >= 0; i--) {
            if (counts[i] == 1) {
                found++;
                if (found == 2) {
                    return String.valueOf((char) ('a' + i));
                }
            }
        }
        return "";
    }
}
