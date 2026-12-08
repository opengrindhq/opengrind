class Solution {
    public long maximumSubsequenceCount(String text, String pattern) {
        char first = pattern.charAt(0), second = pattern.charAt(1);
        long pairs = 0, seenFirst = 0, seenSecond = 0;
        for (char ch : text.toCharArray()) {
            if (ch == second) {
                pairs += seenFirst;
                seenSecond++;
            }
            if (ch == first) seenFirst++;
        }
        return pairs + Math.max(seenFirst, seenSecond);
    }
}
