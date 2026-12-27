class Solution {
    public int distinctEchoSubstrings(String text) {
        int n = text.length();
        HashSet<String> seen = new HashSet<>();
        for (int half = 1; half <= n / 2; half++) {
            for (int start = 0; start + 2 * half <= n; start++) {
                int end = start + 2 * half;
                String piece = text.substring(start, start + half);
                String after = text.substring(start + half, end);
                if (piece.equals(after)) {
                    seen.add(piece + after);
                }
            }
        }
        return seen.size();
    }
}
