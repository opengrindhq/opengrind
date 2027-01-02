class Solution {
    public String makeAntiPalindrome(String s) {
        int n = s.length(), m = n / 2;
        char[] letters = s.toCharArray();
        Arrays.sort(letters);
        do {
            int clash = -1;
            for (int i = 0; i < m; i++) {
                if (letters[i] == letters[n - 1 - i]) { clash = i; break; }
            }
            if (clash == -1) return new String(letters);
        } while (nextArrangement(letters));
        return "-1";
    }

    // Moves to the next arrangement in alphabetical order; false after the last one.
    private boolean nextArrangement(char[] letters) {
        int i = letters.length - 2;
        while (i >= 0 && letters[i] >= letters[i + 1]) i--;
        if (i < 0) return false;
        int j = letters.length - 1;
        while (letters[j] <= letters[i]) j--;
        swap(letters, i, j);
        for (int a = i + 1, b = letters.length - 1; a < b; a++, b--) swap(letters, a, b);
        return true;
    }

    private void swap(char[] letters, int a, int b) {
        char t = letters[a];
        letters[a] = letters[b];
        letters[b] = t;
    }
}
