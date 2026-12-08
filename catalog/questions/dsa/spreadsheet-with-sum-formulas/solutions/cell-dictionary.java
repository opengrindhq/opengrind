class Spreadsheet {
    // Only cells that were set are stored; every other cell reads as 0.
    private final Map<String, Integer> cells = new HashMap<>();

    public Spreadsheet(int rows) {}

    public void setCell(String cell, int value) {
        cells.put(cell, value);
    }

    public void resetCell(String cell) {
        cells.remove(cell);
    }

    public int getValue(String formula) {
        String[] terms = formula.substring(1).split("\\+");
        int total = 0;
        for (String t : terms) {
            if (Character.isDigit(t.charAt(0))) {
                total += Integer.parseInt(t);
            } else {
                total += cells.getOrDefault(t, 0);
            }
        }
        return total;
    }
}
