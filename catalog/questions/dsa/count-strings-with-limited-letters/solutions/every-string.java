class Solution {
    public int countStrings(int n) {
        char[] s = new char[n];
        long total = 0;
        for (char first : new char[] {'a', 'b', 'c'}) {
            s[0] = first;
            long kept = countRest(s, 1);  // valid strings that start with this letter
            total += kept;
        }
        return (int) (total % 1000000007L);
    }

    // Fills every place from k on in every way, and counts the valid strings.
    private long countRest(char[] s, int k) {
        if (k == s.length) return count(s, 'b') <= 1 && count(s, 'c') <= 2 ? 1 : 0;
        long kept = 0;
        for (char next = 'a'; next <= 'c'; next++) {
            s[k] = next;
            kept += countRest(s, k + 1);
        }
        return kept;
    }

    private int count(char[] s, char wanted) {
        int found = 0;
        for (char letter : s) if (letter == wanted) found++;
        return found;
    }
}
