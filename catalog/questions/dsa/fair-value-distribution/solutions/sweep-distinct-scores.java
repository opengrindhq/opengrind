class Solution {
    public int[] assignRewards(int[] points, int[] values) {
        TreeMap<Integer, Integer> need = new TreeMap<>();
        for (int p : points) need.merge(p, 1, Integer::sum);
        TreeMap<Integer, Integer> pool = new TreeMap<>();
        for (int v : values) pool.merge(v, 1, Integer::sum);
        List<int[]> avail = new ArrayList<>();
        for (Map.Entry<Integer, Integer> e : pool.entrySet()) avail.add(new int[]{e.getKey(), e.getValue()});
        Map<Integer, Integer> chosen = new HashMap<>();
        int prev = -1, j = 0;
        for (Map.Entry<Integer, Integer> g : need.entrySet()) {
            while (j < avail.size() && (avail.get(j)[0] <= prev || avail.get(j)[1] < g.getValue())) j++;
            if (j == avail.size()) return new int[0];
            prev = avail.get(j)[0];
            chosen.put(g.getKey(), prev);
            j++;
        }
        int[] out = new int[points.length];
        for (int i = 0; i < points.length; i++) out[i] = chosen.get(points[i]);
        return out;
    }
}
