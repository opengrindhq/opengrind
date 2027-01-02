class Solution {
    public int makeStringGood(String s) {
        int n = s.length();
        int[] counts = new int[26];
        for (int i = 0; i < n; i++) counts[s.charAt(i) - 'a']++;
        int[] present = new int[26];
        int k = 0;
        for (int letter = 0; letter < 26; letter++) {
            if (counts[letter] > 0) present[k++] = letter;
        }
        int tooMuch = 2 * n + 2; // above any real answer
        int best = tooMuch;
        for (int f = 1; f <= n; f++) {
            // Cheapest cost so far with the last letter cleared (none left) or kept at f.
            int clearCost = 0, keepCost = tooMuch;
            int prev = 0; // how many of the last letter s has
            for (int i = 0; i < k; i++) {
                int letter = present[i];
                int count = counts[letter];
                if (i > 0 && present[i - 1] != letter - 1) {
                    // An absent letter lies between: filling it never saves anything, and nothing is passed on over it.
                    clearCost = Math.min(clearCost, keepCost);
                    keepCost = tooMuch;
                    prev = 0;
                }
                // Clearing costs one per occurrence, whether each is deleted or moved on.
                int newClear = Math.min(clearCost, keepCost) + count;
                int shortBy = Math.max(0, f - count);
                int extra = Math.max(0, count - f);
                // A cleared letter can pass on all it had, a kept one only what it had above f.
                int fromCleared = Math.min(prev, shortBy);
                int fromKept = Math.min(Math.max(0, prev - f), shortBy);
                int afterCleared = clearCost + extra + shortBy - fromCleared;
                int afterKept = keepCost + extra + shortBy - fromKept;
                int newKeep = Math.min(afterCleared, afterKept);
                clearCost = newClear;
                keepCost = newKeep;
                prev = count;
            }
            int total = Math.min(clearCost, keepCost);
            best = Math.min(best, total);
        }
        return best;
    }
}
