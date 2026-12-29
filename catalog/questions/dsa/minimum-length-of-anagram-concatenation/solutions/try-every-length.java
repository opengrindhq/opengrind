class Solution {
    public int minAnagramLength(String s) {
        int n = s.length();
        for (int length = 1; length <= n; length++) {
            if (n % length != 0) continue;
            // Sort each piece and compare it with the sorted first piece.
            char[] first = s.substring(0, length).toCharArray();
            Arrays.sort(first);
            boolean ok = true;
            for (int start = length; start < n && ok; start += length) {
                char[] piece = s.substring(start, start + length).toCharArray();
                Arrays.sort(piece);
                ok = Arrays.equals(piece, first);
            }
            if (ok) return length;
        }
        return n;
    }
}
