class Solution {
    public long[] digitsTwoFive(long limit) {
        List<Long> result = new ArrayList<>();
        List<Long> queue = new ArrayList<>(Arrays.asList(2L, 5L));
        for (int i = 0; i < queue.size(); i++) {
            long x = queue.get(i);
            if (x >= limit) continue;
            result.add(x);
            queue.add(x * 10 + 2);
            queue.add(x * 10 + 5);
        }
        long[] out = new long[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
