class Solution {
    public int[] topKSimilar(int[] ratings, int[][] edges, int target, int k) {
        List<Integer> linked = new ArrayList<>();
        for (int[] e : edges) {
            if (e[0] == target) linked.add(e[1]);
            else if (e[1] == target) linked.add(e[0]);
        }
        linked.sort((x, y) -> ratings[x] != ratings[y] ? Integer.compare(ratings[y], ratings[x]) : Integer.compare(x, y));
        int size = Math.min(k, linked.size());
        int[] result = new int[size];
        for (int i = 0; i < size; i++) result[i] = linked.get(i);
        return result;
    }
}
