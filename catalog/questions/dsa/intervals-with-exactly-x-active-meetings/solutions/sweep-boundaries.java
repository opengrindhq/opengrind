class Solution {
    public int[][] exactActiveWindows(int[][] meetings, int x) {
        TreeMap<Integer, Integer> deltas = new TreeMap<>();
        for (int[] m : meetings) {
            deltas.merge(m[0], 1, Integer::sum);
            deltas.merge(m[1], -1, Integer::sum);
        }
        Integer[] times = deltas.keySet().toArray(new Integer[0]);
        List<int[]> result = new ArrayList<>();
        int count = 0;
        for (int i = 0; i + 1 < times.length; i++) {
            int t = times[i];
            int nxt = times[i + 1];
            int change = deltas.get(t);
            count += change;
            if (count == x) {
                if (!result.isEmpty() && result.get(result.size() - 1)[1] == t) {
                    result.get(result.size() - 1)[1] = nxt;
                } else {
                    result.add(new int[]{t, nxt});
                }
            }
        }
        return result.toArray(new int[0][]);
    }
}
