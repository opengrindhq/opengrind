class StockPrice {
    // timestamp -> price, the only up-to-date record
    private final Map<Integer, Integer> prices = new HashMap<>();
    // the largest timestamp recorded so far
    private int latest = 0;
    // {price, timestamp} entries; they may be outdated and are skipped when they reach the top
    private final PriorityQueue<int[]> high = new PriorityQueue<>((a, b) -> Integer.compare(b[0], a[0]));
    private final PriorityQueue<int[]> low = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));

    public void update(int timestamp, int price) {
        prices.put(timestamp, price);
        latest = Math.max(latest, timestamp);
        high.offer(new int[]{price, timestamp});
        low.offer(new int[]{price, timestamp});
    }

    public int current() {
        return prices.get(latest);
    }

    public int maximum() {
        while (prices.get(high.peek()[1]) != high.peek()[0]) {
            high.poll();
        }
        return high.peek()[0];
    }

    public int minimum() {
        while (prices.get(low.peek()[1]) != low.peek()[0]) {
            low.poll();
        }
        return low.peek()[0];
    }
}
