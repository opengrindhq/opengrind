class Solution {
    public long maximumSubsequenceCount(String text, String pattern) {
        char first = pattern.charAt(0), second = pattern.charAt(1);
        long best = 0;
        // Slot k sits just before position k. The last slot sits after the whole text.
        for (int slot = 0; slot <= text.length(); slot++) {
            String withFirst = text.substring(0, slot) + first + text.substring(slot);
            String withSecond = text.substring(0, slot) + second + text.substring(slot);
            long copiesFirst = countCopies(withFirst, first, second);
            long copiesSecond = countCopies(withSecond, first, second);
            best = Math.max(best, Math.max(copiesFirst, copiesSecond));
        }
        return best;
    }

    private long countCopies(String s, char first, char second) {
        long copies = 0, seenFirst = 0;
        for (char ch : s.toCharArray()) {
            // Check the second letter before counting the first, so one position never pairs with itself.
            if (ch == second) copies += seenFirst;
            if (ch == first) seenFirst++;
        }
        return copies;
    }
}
