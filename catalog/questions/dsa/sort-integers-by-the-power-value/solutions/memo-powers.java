class Solution {
    // The power of each number seen so far.
    private final Map<Long, Integer> memo = new HashMap<>();

    public int getKth(int lo, int hi, int k) {
        memo.put(1L, 0);
        Integer[] values = new Integer[hi - lo + 1];
        for (int i = 0; i < values.length; i++) {
            values[i] = lo + i;
        }
        Arrays.sort(values, (a, b) -> {
            int pa = power(a), pb = power(b);
            return pa != pb ? Integer.compare(pa, pb) : Integer.compare(a, b);
        });
        return values[k - 1];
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
            steps++;
            memo.put(path.get(i), steps);
        }
        return steps;
    }
}
