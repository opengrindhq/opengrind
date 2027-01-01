class Solution {
    public int countSpecialPalindromes(String s) {
        char[] chars = new char[s.length()]; // the letter of each block
        int[] lens = new int[s.length()]; // the length of each block
        int m = 0; // how many blocks so far
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (m > 0 && chars[m - 1] == c) {
                lens[m - 1]++;
            } else {
                chars[m] = c;
                lens[m] = 1;
                m++;
            }
        }
        int same = 0; // substrings of one repeated letter
        // Pick a start and a later end inside one block.
        for (int k = 0; k < m; k++) {
            int own = lens[k] * (lens[k] - 1) / 2;
            same += own;
        }
        int total = same;
        // A different middle letter must be a block of one.
        for (int j = 1; j + 1 < m; j++) {
            int before = j - 1;
            int after = j + 1;
            int grow = 0;
            if (lens[j] == 1 && chars[before] == chars[after]) {
                grow = Math.min(lens[before], lens[after]);
            }
            total += grow;
        }
        return total;
    }
}
