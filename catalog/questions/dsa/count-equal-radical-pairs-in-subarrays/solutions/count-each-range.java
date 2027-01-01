class Solution {
    private static int radical(int x) {
        int r = 1;
        for (int p = 2; p * p <= x; p++) {
            if (x % p == 0) {
                r *= p;
                while (x % p == 0) x /= p;
            }
        }
        return x > 1 ? r * x : r;
    }

    public long[] countPairs(int[] a, int[] left, int[] right) {
        int[] rads = new int[a.length];
        for (int i = 0; i < a.length; i++) rads[i] = radical(a[i]);
        long[] answers = new long[left.length];
        for (int q = 0; q < left.length; q++) {
            Map<Integer, Integer> cnt = new HashMap<>();
            long total = 0;
            for (int i = left[q]; i <= right[q]; i++) {
                int rad = rads[i];
                int same = cnt.getOrDefault(rad, 0);
                total += same;
                cnt.put(rad, same + 1);
            }
            answers[q] = total;
        }
        return answers;
    }
}
