class MovieRentingSystem {
    private final Map<Long, Integer> price = new HashMap<>();
    private final Set<Long> rented = new HashSet<>();
    private final Set<Long> inAvailable = new HashSet<>();
    private final Set<Long> inRented = new HashSet<>();
    // Free copies per movie, as {price, shop}. An entry may be stale: its copy might be rented.
    private final Map<Integer, PriorityQueue<int[]>> available = new HashMap<>();
    // Rented copies, as {price, shop, movie}. Stale entries are dropped when they reach the top.
    private final PriorityQueue<int[]> rentedHeap = new PriorityQueue<>((a, b) -> {
        if (a[0] != b[0]) return Integer.compare(a[0], b[0]);
        if (a[1] != b[1]) return Integer.compare(a[1], b[1]);
        return Integer.compare(a[2], b[2]);
    });

    private static long key(int shop, int movie) {
        return (long) shop * 10001 + movie;
    }

    public MovieRentingSystem(int n, int[][] entries) {
        for (int[] e : entries) {
            long k = key(e[0], e[1]);
            price.put(k, e[2]);
            available.computeIfAbsent(e[1], m -> new PriorityQueue<>((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1])))
                .add(new int[]{e[2], e[0]});
            inAvailable.add(k);
        }
    }

    public List<Integer> search(int movie) {
        PriorityQueue<int[]> heap = available.get(movie);
        List<int[]> found = new ArrayList<>();
        while (heap != null && !heap.isEmpty() && found.size() < 5) {
            int[] top = heap.poll();
            long k = key(top[1], movie);
            boolean isRented = rented.contains(k);
            if (isRented) {
                inAvailable.remove(k);
                continue;
            }
            found.add(top);
        }
        List<Integer> shops = new ArrayList<>();
        for (int[] f : found) {
            heap.add(f);
            shops.add(f[1]);
        }
        return shops;
    }

    public void rent(int shop, int movie) {
        long k = key(shop, movie);
        rented.add(k);
        if (inRented.add(k)) rentedHeap.add(new int[]{price.get(k), shop, movie});
    }

    public void drop(int shop, int movie) {
        long k = key(shop, movie);
        rented.remove(k);
        if (inAvailable.add(k)) available.get(movie).add(new int[]{price.get(k), shop});
    }

    public List<List<Integer>> report() {
        List<int[]> found = new ArrayList<>();
        while (!rentedHeap.isEmpty() && found.size() < 5) {
            int[] top = rentedHeap.poll();
            long k = key(top[1], top[2]);
            boolean isFree = !rented.contains(k);
            if (isFree) {
                inRented.remove(k);
                continue;
            }
            found.add(top);
        }
        List<List<Integer>> result = new ArrayList<>();
        for (int[] f : found) {
            rentedHeap.add(f);
            result.add(Arrays.asList(f[1], f[2]));
        }
        return result;
    }
}
