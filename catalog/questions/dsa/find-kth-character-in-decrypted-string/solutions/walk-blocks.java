class Solution {
    public char kthCharacter(String s, long k) {
        long total = 0;
        int i = 0, n = s.length();
        while (i < n) {
            int j = i;
            while (j < n && Character.isLetter(s.charAt(j))) j++;
            String sub = s.substring(i, j);
            int e = j;
            while (e < n && Character.isDigit(s.charAt(e))) e++;
            long count = Long.parseLong(s.substring(j, e));
            i = e;
            long block = (long) sub.length() * count;
            if (k <= total + block) return sub.charAt((int) ((k - total - 1) % sub.length()));
            total += block;
        }
        return '?';
    }
}
