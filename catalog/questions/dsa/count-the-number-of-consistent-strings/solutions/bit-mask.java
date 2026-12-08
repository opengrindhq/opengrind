class Solution {
    public int countConsistentStrings(String allowed, String[] words) {
        int allowedBits = 0;
        for (char c : allowed.toCharArray()) allowedBits |= 1 << (c - 'a');
        int count = 0;
        for (String word : words) {
            int bits = 0;
            for (char c : word.toCharArray()) bits |= 1 << (c - 'a');
            if ((bits & ~allowedBits) == 0) count++;
        }
        return count;
    }
}
