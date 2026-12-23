class Solution {
    public int maxLength(String[] arr) {
        int best = 0;
        int n = arr.length;
        for (int mask = 0; mask < (1 << n); mask++) { // each bit of mask says whether one word is taken
            StringBuilder joined = new StringBuilder();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) joined.append(arr[i]);
            }
            Set<Character> letters = new HashSet<>();
            for (int i = 0; i < joined.length(); i++) letters.add(joined.charAt(i));
            // As many different letters as letters: nothing repeats.
            if (letters.size() == joined.length()) best = Math.max(best, joined.length());
        }
        return best;
    }
}
