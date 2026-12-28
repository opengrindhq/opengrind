class StockBoard {
    // stock -> its newest price
    private final Map<String, Integer> priceOf = new HashMap<>();
    // price -> how many stocks hold it now, in price order
    private final TreeMap<Integer, Integer> count = new TreeMap<>();

    public StockBoard() {
    }

    public void update(String name, int price) {
        // Take the stock off its old price before it joins the new one.
        Integer old = priceOf.put(name, price);
        if (old != null) {
            int left = count.get(old) - 1;
            if (left == 0) {
                count.remove(old);
            } else {
                count.put(old, left);
            }
        }
        count.merge(price, 1, Integer::sum);
    }

    public long query(int k) {
        long total = 0;
        int left = k;
        for (Map.Entry<Integer, Integer> e : count.descendingMap().entrySet()) {
            if (left == 0) {
                break;
            }
            int p = e.getKey();
            int held = e.getValue();
            int take = Math.min(held, left);
            total += (long) p * take;
            left -= take;
        }
        return total;
    }
}
