class Solution {
    public int[] recoverArray(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int lowest = values[0];
        for (int high : values) {
            int gap = high - lowest;
            if (gap <= 0 || gap % 2 != 0) continue;
            int k = gap / 2;
            TreeMap<Integer, Integer> counts = new TreeMap<>();
            for (int v : values) counts.merge(v, 1, Integer::sum);
            List<Integer> keys = new ArrayList<>(counts.keySet());
            int[] arr = new int[values.length / 2];
            int size = 0;
            boolean ok = true;
            for (int v : keys) {
                int c = counts.get(v);
                if (c == 0) continue;
                Integer up = counts.get(v + 2 * k);
                if (up == null || up < c) {
                    ok = false;
                    break;
                }
                counts.put(v + 2 * k, up - c);
                counts.put(v, 0);
                for (int t = 0; t < c; t++) arr[size++] = v + k;
            }
            if (ok) return arr;
        }
        return new int[0];
    }
}
