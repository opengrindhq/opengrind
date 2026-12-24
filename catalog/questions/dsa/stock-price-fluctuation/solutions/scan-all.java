class StockPrice {
    private final Map<Integer, Integer> prices = new HashMap<>();  // timestamp -> price

    public void update(int timestamp, int price) {
        prices.put(timestamp, price);
    }

    public int current() {
        int latest = Collections.max(prices.keySet());
        return prices.get(latest);
    }

    public int maximum() {
        return Collections.max(prices.values());
    }

    public int minimum() {
        return Collections.min(prices.values());
    }
}
