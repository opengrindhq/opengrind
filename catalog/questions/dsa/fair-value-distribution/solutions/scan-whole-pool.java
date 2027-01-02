class Solution {
    public int[] assignRewards(int[] points, int[] values) {
        TreeMap<Integer, Integer> groups = new TreeMap<>();
        for (int p : points) groups.merge(p, 1, Integer::sum);
        Map<Integer, Integer> counts = new HashMap<>();
        for (int v : values) counts.merge(v, 1, Integer::sum);
        List<int[]> pool = new ArrayList<>();
        for (Map.Entry<Integer, Integer> e : counts.entrySet()) pool.add(new int[]{e.getKey(), e.getValue()});
        Map<Integer, Integer> chosen = new HashMap<>();
        int prev = -1;
        for (Map.Entry<Integer, Integer> group : groups.entrySet()) {
            int score = group.getKey(), players = group.getValue();
            int best = -1;
            for (int j = 0; j < pool.size(); j++) {
                int value = pool.get(j)[0], copies = pool.get(j)[1];
                if (value > prev && copies >= players) {
                    if (best == -1 || value < pool.get(best)[0]) best = j;
                }
            }
            if (best == -1) return new int[0];
            prev = pool.get(best)[0];
            chosen.put(score, prev);
        }
        int[] result = new int[points.length];
        for (int i = 0; i < points.length; i++) result[i] = chosen.get(points[i]);
        return result;
    }
}
