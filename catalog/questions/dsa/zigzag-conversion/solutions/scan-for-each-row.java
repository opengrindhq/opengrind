class Solution {
    public String convert(String s, int numRows) {
        if (numRows == 1) {
            return s;
        }
        int n = s.length();
        int bottom = numRows - 1;
        int period = 2 * bottom;  // letters in one trip down and back up
        int[] rowOf = new int[n];
        for (int i = 0; i < n; i++) {
            int k = i % period;  // the letter's place in its trip
            int row = k <= bottom ? k : period - k;
            rowOf[i] = row;
        }
        StringBuilder result = new StringBuilder();
        for (int r = 0; r < numRows; r++) {
            for (int i = 0; i < n; i++) {
                if (rowOf[i] == r) {
                    result.append(s.charAt(i));
                }
            }
        }
        return result.toString();
    }
}
