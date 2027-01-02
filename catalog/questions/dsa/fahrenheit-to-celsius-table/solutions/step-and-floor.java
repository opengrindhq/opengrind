class Solution {
    public List<String> fahrenheitTable(int start, int end, int step) {
        List<String> rows = new ArrayList<>();
        for (int f = start; f <= end; f += step) {
            int product = (f - 32) * 5;
            int c = Math.floorDiv(product, 9);  // rounds down, below zero too
            rows.add(f + " " + c);
        }
        return rows;
    }
}
