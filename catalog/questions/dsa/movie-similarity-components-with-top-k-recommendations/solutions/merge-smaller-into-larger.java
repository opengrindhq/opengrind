class RecommendationIndex {
    private int[] parent;
    private List<PriorityQueue<int[]>> heaps = new ArrayList<>();

    public RecommendationIndex(int[] ratings) {
        parent = new int[ratings.length];
        for (int i = 0; i < ratings.length; i++) {
            parent[i] = i;
            // Each group keeps a heap of {rating, movie}, ordered so the best movie is in front.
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
        int large = find(a), small = find(b);
        if (large == small) return false;
        if (heaps.get(large).size() < heaps.get(small).size()) {
            int t = large;
            large = small;
            small = t;
        }
        heaps.get(large).addAll(heaps.get(small));
        heaps.get(small).clear();
        parent[small] = large;
        return true;
    }

    public int[] recommend(int movie, int k) {
        PriorityQueue<int[]> heap = heaps.get(find(movie));
        List<int[]> taken = new ArrayList<>();
        List<Integer> result = new ArrayList<>();
        while (!heap.isEmpty() && result.size() < k) {
            int[] front = heap.poll();
            taken.add(front);
            int other = front[1];
            if (other != movie) result.add(other);
        }
        // Put every entry back, so later queries see the whole group.
        heap.addAll(taken);
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
