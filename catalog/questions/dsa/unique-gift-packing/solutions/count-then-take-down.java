class Solution {
    public int maxPacked(int[] items) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int x : items) {
            count.merge(x, 1, Integer::sum);
        }
        int[] freqs = count.values().stream().mapToInt(Integer::intValue).sorted().toArray();
        int total = 0;
        int cap = items.length;
        for (int i = freqs.length - 1; i >= 0; i--) {
            int f = freqs[i];
            int take = Math.min(f, cap);
            if (take <= 0) {
                break;
            }
            total += take;
            cap = take - 1;
        }
        return total;
    }
}
