class Solution {
    // The power of each number seen so far.
    private final Map<Long, Integer> memo = new HashMap<>();

    public int getKth(int lo, int hi, int k) {
        memo.put(1L, 0);
        List<int[]> items = new ArrayList<>();  // {power, number}
        for (int x = lo; x <= hi; x++) {
            int steps = power(x);
            items.add(new int[]{steps, x});
        }
        // By power, then by number.
        items.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        return items.get(k - 1)[1];
    }

    // Walk forward until a number with a known power, then fill the path back in.
    private int power(long x) {
        List<Long> path = new ArrayList<>();
        while (!memo.containsKey(x)) {
            path.add(x);
            x = x % 2 == 0 ? x / 2 : 3 * x + 1;
        }
        int steps = memo.get(x);
        for (int i = path.size() - 1; i >= 0; i--) {
            long y = path.get(i);
            steps++;
            memo.put(y, steps);
        }
        return steps;
    }
}
