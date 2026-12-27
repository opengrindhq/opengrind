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
        // Drop the "=", then split "X+Y" into its two terms.
        String[] terms = formula.substring(1).split("\\+");
        int total = 0;
        for (String term : terms) {
            int number;
            if (Character.isDigit(term.charAt(0))) {
                number = Integer.parseInt(term);
            } else {
                number = cells.getOrDefault(term, 0);
            }
            total += number;
        }
        return total;
    }
}
