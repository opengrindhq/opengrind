class Solution {
    public List<String> fahrenheitTable(int start, int end, int step) {
        List<String> rows = new ArrayList<>();
        for (int f = start; f <= end; f += step) {
            rows.add(f + " " + Math.floorDiv((f - 32) * 5, 9));
        }
        return rows;
    }
}
