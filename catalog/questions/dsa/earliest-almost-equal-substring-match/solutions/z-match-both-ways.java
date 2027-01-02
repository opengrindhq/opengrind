class Solution {
    public int minStartingIndex(String s, String pattern) {
        int n = s.length(), m = pattern.length();
        String reversedS = new StringBuilder(s).reverse().toString();
        String reversedPattern = new StringBuilder(pattern).reverse().toString();
        int[] fronts = zFunction(pattern + "#" + s);
        int[] backs = zFunction(reversedPattern + "#" + reversedS);
        int need = m - 1; // all the letters but one
        for (int start = 0; start + m <= n; start++) {
            int end = start + m - 1;
            int mirror = m + 1 + (n - 1 - end); // where s[end] sits in the reversed line
            int front = fronts[m + 1 + start]; // letters that agree, reading from the left
            int back = backs[mirror]; // letters that agree, reading from the right
            int agree = front + back;
            if (agree >= need) return start;
        }
        return -1;
    }

    private static int[] zFunction(String line) {
        int size = line.length();
        int[] z = new int[size];
        int left = 0, right = 0; // the box: the match found so far that reaches furthest right
        for (int i = 1; i < size; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left; // the same place in the front of line
                int room = right - i; // letters left in the box
                known = Math.min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < size && line.charAt(z[i]) == line.charAt(i + z[i])) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        return z;
    }
}
