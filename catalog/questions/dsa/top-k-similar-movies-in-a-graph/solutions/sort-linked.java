class Solution {
    public int[] topKSimilar(int[] ratings, int[][] edges, int target, int k) {
        List<Integer> linked = new ArrayList<>();
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            if (a == target) linked.add(b);
            else if (b == target) linked.add(a);
        }
        List<Integer> ranked = new ArrayList<>(linked);
        ranked.sort((x, y) -> ratings[x] != ratings[y] ? Integer.compare(ratings[y], ratings[x]) : Integer.compare(x, y));
        int[] best = new int[Math.min(k, ranked.size())];
        for (int i = 0; i < best.length; i++) best[i] = ranked.get(i);
        return best;
    }
}
