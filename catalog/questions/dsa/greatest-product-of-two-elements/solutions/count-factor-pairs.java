class Solution {
    public int greatestProductPair(int[] arr) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int v : arr) count.merge(v, 1, Integer::sum);
        List<Integer> values = new ArrayList<>(count.keySet());
        values.sort(Collections.reverseOrder());
        for (int x : values) {
            for (int a = 1; a * a <= x; a++) {
                if (x % a != 0) continue;
                int b = x / a;
                if (a == b) {
                    if (count.getOrDefault(a, 0) >= 2) return x;
                } else if (count.containsKey(a) && count.containsKey(b)) {
                    return x;
                }
            }
        }
        return -1;
    }
}
