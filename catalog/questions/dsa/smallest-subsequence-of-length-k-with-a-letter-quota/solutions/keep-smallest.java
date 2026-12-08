class Solution {
    public String smallestSubsequence(String s, int k, char letter, int repetition) {
        int n = s.length();
        // later[i] counts the copies of letter from position i to the end.
        int[] later = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            later[i] = later[i + 1] + (s.charAt(i) == letter ? 1 : 0);
        }
        char[] kept = new char[n];
        int size = 0;
        int keptLetters = 0;
        for (int i = 0; i < n; i++) {
            char c = s.charAt(i);
            while (size > 0 && kept[size - 1] > c) {
                char top = kept[size - 1];
                // Dropping the top must still leave room to reach length k.
                if (size - 1 + (n - i) < k) break;
                // Dropping a copy of letter must still leave enough copies to meet the quota.
                if (top == letter && keptLetters - 1 + later[i] < repetition) break;
                if (top == letter) keptLetters--;
                size--;
            }
            if (size < k) {
                if (c == letter) {
                    kept[size++] = c;
                    keptLetters++;
                } else if (k - size - 1 >= repetition - keptLetters) {
                    // Keep room for the copies of letter still owed.
                    kept[size++] = c;
                }
            }
        }
        return new String(kept, 0, size);
    }
}
