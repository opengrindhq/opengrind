class Solution {
    public int[][] exactActiveWindows(int[][] meetings, int x) {
        TreeSet<Integer> moments = new TreeSet<>();
        for (int[] m : meetings) {
            moments.add(m[0]);
            moments.add(m[1]);
        }
        Integer[] times = moments.toArray(new Integer[0]);
        List<int[]> result = new ArrayList<>();
        for (int i = 0; i + 1 < times.length; i++) {
            int t = times[i];
            int nxt = times[i + 1];
            int count = 0;
            for (int[] m : meetings) {
                if (m[0] <= t && t < m[1]) count++;
            }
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
