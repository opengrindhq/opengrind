class Solution {
    public String smallestSubsequence(String s, int k, char letter, int repetition) {
        int n = s.length();
        int[] later = countLater(s, letter);
        char[] kept = new char[n];
        int size = 0;
        int keptLetters = 0;
        for (int i = 0; i < n; i++) {
            char c = s.charAt(i);
            int rest = n - i; // characters still to read, this one included
            int ahead = later[i]; // copies of letter among them
            while (size > 0 && kept[size - 1] > c) {
                char top = kept[size - 1];
                int below = size - 1;
                int longest = below + rest; // the longest string we could still build without the top
                if (longest < k) break;
                if (top == letter) {
                    int others = keptLetters - 1;
                    int copies = others + ahead; // the most copies we could still have without the top
                    if (copies < repetition) break;
                    keptLetters = others;
                }
                size--;
            }
            if (size < k) {
                int owed = repetition - keptLetters; // copies the quota still needs
                int free = k - size - 1; // places left once this character joins
                if (c == letter) {
                    kept[size++] = c;
                    keptLetters++;
                } else if (free >= owed) {
                    kept[size++] = c;
                }
            }
        }
        return new String(kept, 0, size);
    }

    // later[i] counts the copies of letter from position i to the end.
    private int[] countLater(String s, char letter) {
        int n = s.length();
        int[] later = new int[n + 1];
        for (int j = n - 1; j >= 0; j--) {
            later[j] = later[j + 1] + (s.charAt(j) == letter ? 1 : 0);
        }
        return later;
    }
}
