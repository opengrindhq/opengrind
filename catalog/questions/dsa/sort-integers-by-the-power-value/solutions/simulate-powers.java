class Solution {
    public int getKth(int lo, int hi, int k) {
        List<int[]> items = new ArrayList<>();  // {power, number}
        for (int x = lo; x <= hi; x++) {
            int steps = power(x);
            items.add(new int[]{steps, x});
        }
        // By power, then by number.
        items.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        return items.get(k - 1)[1];
    }

    private int power(long x) {
        int steps = 0;
        while (x != 1) {
            x = x % 2 == 0 ? x / 2 : 3 * x + 1;
            steps++;
        }
        return steps;
    }
}
