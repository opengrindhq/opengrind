class Solution {
    public boolean areOccurrencesEqual(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        int target = 0;
        for (int c : counts) {
            if (c > 0) {
                if (target == 0) {
                    target = c;
                } else if (c != target) {
                    return false;
                }
            }
        }
        return true;
    }
}
