class MovieRentingSystem {
    private final int[][] copies;  // each copy as {shop, movie, price}
    private final Set<Long> rented = new HashSet<>();  // the copies that are out now

    private static long key(int shop, int movie) {
        return (long) shop * 10001 + movie;
    }

    public MovieRentingSystem(int n, int[][] entries) {
        copies = entries;
    }

    public List<Integer> search(int movie) {
        List<int[]> options = new ArrayList<>();
        for (int[] copy : copies) {
            if (copy[1] == movie && !rented.contains(key(copy[0], copy[1]))) options.add(copy);
        }
        options.sort((a, b) -> a[2] != b[2] ? Integer.compare(a[2], b[2]) : Integer.compare(a[0], b[0]));
        List<Integer> shops = new ArrayList<>();
        for (int i = 0; i < options.size() && i < 5; i++) shops.add(options.get(i)[0]);
        return shops;
    }

    public void rent(int shop, int movie) {
        rented.add(key(shop, movie));
    }

    public void drop(int shop, int movie) {
        rented.remove(key(shop, movie));
    }

    public List<List<Integer>> report() {
        List<int[]> options = new ArrayList<>();
        for (int[] copy : copies) {
            if (rented.contains(key(copy[0], copy[1]))) options.add(copy);
        }
        options.sort((a, b) -> {
            if (a[2] != b[2]) return Integer.compare(a[2], b[2]);
            if (a[0] != b[0]) return Integer.compare(a[0], b[0]);
            return Integer.compare(a[1], b[1]);
        });
        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i < options.size() && i < 5; i++) {
            result.add(Arrays.asList(options.get(i)[0], options.get(i)[1]));
        }
        return result;
    }
}
