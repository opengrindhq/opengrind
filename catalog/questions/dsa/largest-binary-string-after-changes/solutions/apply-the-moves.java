class Solution {
    public String maximumBinaryString(String binary) {
        char[] cells = binary.toCharArray();
        // Where the zero we are keeping stands now. -1 until we meet one.
        int lone = -1;
        for (int i = 0; i < cells.length; i++) {
            if (cells[i] == '1') {
                continue;
            }
            if (lone == -1) {
                lone = i;
                continue;
            }
            // Step this zero left, one 10 -> 01 at a time, until it touches the kept zero.
            for (int left = i - 1; left > lone; left--) {
                replace(cells, left, "01");
            }
            // Now they are a 00 pair. Make it 10, and the kept zero is one place further right.
            replace(cells, lone, "10");
            lone++;
        }
        return new String(cells);
    }

    private void replace(char[] chars, int left, String pair) {
        chars[left] = pair.charAt(0);
        chars[left + 1] = pair.charAt(1);
    }
}
