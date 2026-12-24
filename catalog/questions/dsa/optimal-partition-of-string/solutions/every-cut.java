class Solution {
    public int partitionString(String s) {
        int n = s.length();
        int[] best = new int[n + 1];  // best[i]: the fewest pieces for the first i letters
        Arrays.fill(best, 1_000_000_000);
        best[0] = 0;
        int start = 0;  // where the last piece of this best cover begins
        for (int i = 1; i <= n; i++) {
            for (int j = 0; j < i; j++) {
                String piece = s.substring(j, i);
                Set<Character> letters = new HashSet<>();
                for (char letter : piece.toCharArray()) letters.add(letter);
                if (letters.size() == piece.length() && best[j] + 1 < best[i]) {
                    best[i] = best[j] + 1;
                    start = j;
                }
            }
        }
        return best[n];
    }
}
