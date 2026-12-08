class Solution {
    public int intersectionSizeTwo(int[][] intervals) {
        int[][] sorted = intervals.clone();
        Arrays.sort(sorted, (x, y) -> x[1] != y[1] ? Integer.compare(x[1], y[1]) : Integer.compare(y[0], x[0]));
        // a < b are the two largest numbers chosen so far; -2 is below every start.
        int a = -2, b = -2, size = 0;
        for (int[] iv : sorted) {
            int start = iv[0], end = iv[1];
            if (start > b) {
                a = end - 1;
                b = end;
                size += 2;
            } else if (start > a) {
                a = b;
                b = end;
                size += 1;
            }
        }
        return size;
    }
}
