class Solution {
    public String getSmallestString(int n, int k) {
        // Go through every string of length n in dictionary order and return the first one with the right total.
        char[] letters = new char[n];
        Arrays.fill(letters, 'a');
        while (true) {
            int total = 0;
            for (char c : letters) total += c - 'a' + 1;
            if (total == k) return new String(letters);
            // The next string: each 'z' at the end goes back to 'a', and the letter before them moves up by one.
            int i = n - 1;
            while (i >= 0 && letters[i] == 'z') {
                letters[i] = 'a';
                i--;
            }
            if (i < 0) return "";
            letters[i]++;
        }
    }
}
