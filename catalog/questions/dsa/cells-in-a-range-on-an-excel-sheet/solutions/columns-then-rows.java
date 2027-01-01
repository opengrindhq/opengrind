class Solution {
    public List<String> cellsInRange(String s) {
        int firstCol = s.charAt(0), firstRow = s.charAt(1) - '0';
        int lastCol = s.charAt(3), lastRow = s.charAt(4) - '0';
        List<String> cells = new ArrayList<>();
        for (int col = firstCol; col <= lastCol; col++) {
            String letter = String.valueOf((char) col);
            for (int row = firstRow; row <= lastRow; row++) {
                String cell = letter + row;
                cells.add(cell);
            }
        }
        return cells;
    }
}
