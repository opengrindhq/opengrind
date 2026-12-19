class Solution {
    public int characterReplacement(String s, int k) {
        int[] count = new int[26];
        int left = 0;
        int top = 0;  // the most times one letter has filled the window so far
        for (int right = 0; right < s.length(); right++) {
            int c = s.charAt(right) - 'A';
            count[c]++;
            top = Math.max(top, count[c]);
            int size = right - left + 1;  // the window with the new letter in it
            int changes = size - top;  // letters to change so the window is one letter
            if (changes > k) {
                count[s.charAt(left) - 'A']--;
                left++;
            }
            int length = right - left + 1;  // the window kept: the longest fit found so far
        }
        return s.length() - left;
    }
}
