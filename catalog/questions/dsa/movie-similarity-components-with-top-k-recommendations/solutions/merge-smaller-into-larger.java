class RecommendationIndex {
    private int[] parent;
    private List<PriorityQueue<int[]>> heaps = new ArrayList<>();

    public RecommendationIndex(int[] ratings) {
        parent = new int[ratings.length];
        for (int i = 0; i < ratings.length; i++) {
            parent[i] = i;
            PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> x[0] != y[0] ? Integer.compare(y[0], x[0]) : Integer.compare(x[1], y[1]));
            heap.add(new int[]{ratings[i], i});
            heaps.add(heap);
        }
    }

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public boolean addSimilarity(int a, int b) {
        int ra = find(a), rb = find(b);
        if (ra == rb) return false;
        if (heaps.get(ra).size() < heaps.get(rb).size()) {
            int t = ra;
            ra = rb;
            rb = t;
        }
        heaps.get(ra).addAll(heaps.get(rb));
        heaps.get(rb).clear();
        parent[rb] = ra;
        return true;
    }

    public int[] recommend(int movie, int k) {
        PriorityQueue<int[]> heap = heaps.get(find(movie));
        List<int[]> taken = new ArrayList<>();
        List<Integer> result = new ArrayList<>();
        while (!heap.isEmpty() && result.size() < k) {
            int[] item = heap.poll();
            taken.add(item);
            if (item[1] != movie) result.add(item[1]);
        }
        heap.addAll(taken);
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
