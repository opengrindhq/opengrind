class Solution {
    public int[] jumpingNumbers(int n) {
        ArrayDeque<Long> queue = new ArrayDeque<>();
        for (long d = 0; d <= 9; d++) queue.add(d);
        List<Integer> result = new ArrayList<>();
        while (!queue.isEmpty()) {
            long x = queue.poll();
            if (x > n) break;
            result.add((int) x);
            if (x == 0) continue;
            int last = (int) (x % 10);
            for (int d = last - 1; d <= last + 1; d += 2) {
                if (d < 0 || d > 9) continue;
                long child = x * 10 + d;
                if (child <= n) queue.add(child);
            }
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
