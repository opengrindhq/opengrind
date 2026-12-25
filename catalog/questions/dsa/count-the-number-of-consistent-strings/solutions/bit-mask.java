class Solution {
    public int countConsistentStrings(String allowed, String[] words) {
        int allowedBits = 0;
        for (char allowedLetter : allowed.toCharArray()) allowedBits |= 1 << (allowedLetter - 'a');
        int count = 0;
        for (String word : words) {
            int wordBits = 0;
            for (char letter : word.toCharArray()) wordBits |= 1 << (letter - 'a');
            int outside = wordBits & ~allowedBits;
            if (outside == 0) count++;
        }
        return count;
    }
}
