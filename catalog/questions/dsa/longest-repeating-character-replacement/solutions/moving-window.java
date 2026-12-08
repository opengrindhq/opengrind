class Solution {
    public int characterReplacement(String s, int k) {
        int[] count = new int[26];
        int left = 0;
        int top = 0;  // the best letter count seen in any window so far
        for (int right = 0; right < s.length(); right++) {
            count[s.charAt(right) - 'A']++;
            top = Math.max(top, count[s.charAt(right) - 'A']);
            if (right - left + 1 - top > k) {
                count[s.charAt(left) - 'A']--;
                left++;
            }
        }
        return s.length() - left;
    }
}
