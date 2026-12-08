class StockBoard {
    private final Map<String, Integer> priceOf = new HashMap<>();
    private final TreeMap<Integer, Integer> counts = new TreeMap<>();

    public StockBoard() {
    }

    public void update(String name, int price) {
        Integer old = priceOf.put(name, price);
        if (old != null) {
            int left = counts.get(old) - 1;
            if (left == 0) {
                counts.remove(old);
            } else {
                counts.put(old, left);
            }
        }
        counts.merge(price, 1, Integer::sum);
    }

    public long query(int k) {
        long total = 0;
        int left = k;
        for (Map.Entry<Integer, Integer> e : counts.descendingMap().entrySet()) {
            if (left == 0) {
                break;
            }
            int take = Math.min(e.getValue(), left);
            total += (long) e.getKey() * take;
            left -= take;
        }
        return total;
    }
}
