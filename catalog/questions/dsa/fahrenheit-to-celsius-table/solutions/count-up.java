class Solution {
    public List<String> fahrenheitTable(int start, int end, int step) {
        List<String> rows = new ArrayList<>();
        for (int f = start; f <= end; f += step) {
            int product = (f - 32) * 5;
            int c = -18;  // low enough for every f from 1 up
            while (9 * (c + 1) <= product) c++;  // does one degree more still fit?
            rows.add(f + " " + c);
        }
        return rows;
    }
}
