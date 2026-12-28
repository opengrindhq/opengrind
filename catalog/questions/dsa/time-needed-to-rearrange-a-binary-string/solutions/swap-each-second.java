class Solution {
    public int secondsToRemoveOccurrences(String s) {
        int seconds = 0;
        while (s.contains("01")) {
            char[] cells = s.toCharArray();
            int i = 0;
            while (i < cells.length - 1) {
                if (cells[i] == '0' && cells[i + 1] == '1') {
                    cells[i] = '1';
                    cells[i + 1] = '0';
                    i += 2;  // the 1 of this pair cannot start another 01 this second
                } else {
                    i++;
                }
            }
            s = new String(cells);
            seconds++;
        }
        return seconds;
    }
}
