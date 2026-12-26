class Solution {
    public boolean areOccurrencesEqual(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            char letter = s.charAt(i);
            int count = counts[letter - 'a'] + 1;
            counts[letter - 'a'] = count;
        }
        int target = 0; // 0 means no target yet
        for (int otherCount : counts) {
            if (otherCount > 0) { // a count of 0 is a letter that isn't in s
                if (target == 0) {
                    target = otherCount;
                } else if (otherCount != target) {
                    return false; // two letters with different counts settle it
                }
            }
        }
        return true;
    }
}
