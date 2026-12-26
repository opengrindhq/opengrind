class Solution {
    public char kthCharacter(String s, long k) {
        long before = 0;  // characters of the decrypted string that come before this piece
        int i = 0, n = s.length();
        while (i < n) {
            int j = i;
            while (j < n && Character.isLetter(s.charAt(j))) j++;
            String letters = s.substring(i, j);
            int e = j;
            while (e < n && Character.isDigit(s.charAt(e))) e++;
            long count = Long.parseLong(s.substring(j, e));
            i = e;
            long size = (long) letters.length() * count;
            long last = before + size;  // the piece's last position
            if (k <= last) {
                long inside = k - before - 1;  // the piece's characters before position k
                int place = (int) (inside % letters.length());
                return letters.charAt(place);
            }
            before = last;
        }
        return '?';
    }
}
