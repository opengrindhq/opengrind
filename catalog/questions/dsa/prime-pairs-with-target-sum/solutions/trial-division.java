class Solution {
    // The first number from 2 up that divides v. A prime has only itself.
    private int smallestDivisor(int v) {
        if (v < 2) return 0; // 1 is not prime
        for (int d = 2; d * d <= v; d++) {
            if (v % d == 0) return d;
        }
        return v;
    }

    public List<List<Integer>> findPrimePairs(int n) {
        List<List<Integer>> pairs = new ArrayList<>();
        for (int x = 1; x <= n / 2; x++) {
            int y = n - x;
            int xDivisor = smallestDivisor(x);
            if (xDivisor == x) {
                int yDivisor = smallestDivisor(y);
                if (yDivisor == y) pairs.add(List.of(x, y));
            }
        }
        return pairs;
    }
}
