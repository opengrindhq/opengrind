class Solution {
    public String minWindow(String s, String t) {
        int[] need = new int[128]; // above zero: copies the window still owes; below zero: spare copies in it
        for (char ch : t.toCharArray()) {
            need[ch]++;
        }
        int missing = t.length();
        int bestStart = 0, bestLen = Integer.MAX_VALUE, left = 0;
        for (int right = 0; right < s.length(); right++) {
            char ch = s.charAt(right);
            if (need[ch] > 0) {
                missing--;
            }
            need[ch]--;
            if (missing == 0) {
                // Drop spare letters from the left while the window still holds everything.
                while (need[s.charAt(left)] < 0) {
                    char spare = s.charAt(left);
                    need[spare]++;
                    left++;
                }
                int length = right - left + 1;
                if (length < bestLen) {
                    bestStart = left;
                    bestLen = length;
                }
                // Give up one needed letter, so the window is incomplete again.
                char dropped = s.charAt(left);
                need[dropped]++;
                missing++;
                left++;
            }
        }
        return bestLen == Integer.MAX_VALUE ? "" : s.substring(bestStart, bestStart + bestLen);
    }
}
