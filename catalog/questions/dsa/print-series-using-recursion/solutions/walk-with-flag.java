class Solution {
    public int[] printSeries(int n, int k) {
        List<Integer> out = new ArrayList<>();
        walk(n, true, n, k, out);
        int[] result = new int[out.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = out.get(i);
        }
        return result;
    }

    private void walk(int x, boolean falling, int n, int k, List<Integer> out) {
        if (falling) {
            out.add(x);
            if (x <= 0) {
                walk(x + k, false, n, k, out);
            } else {
                walk(x - k, true, n, k, out);
            }
        } else {
            if (x > n) {
                return;
            }
            out.add(x);
            walk(x + k, false, n, k, out);
        }
    }
}
