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
        // A first letter at the start pairs with every second letter; a second letter at the end pairs with every first.
        long fromStart = pairs + seenSecond;
        long fromEnd = pairs + seenFirst;
        long best = Math.max(fromStart, fromEnd);
        return best;
    }
}
