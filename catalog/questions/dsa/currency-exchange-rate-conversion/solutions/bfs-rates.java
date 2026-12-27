class Solution {
    public double exchangeRate(int n, int[][] pairs, double[] rates, int source, int target) {
        List<List<Integer>> to = new ArrayList<>();
        List<List<Double>> factor = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            to.add(new ArrayList<>());
            factor.add(new ArrayList<>());
        }
        for (int i = 0; i < pairs.length; i++) {
            int a = pairs[i][0], b = pairs[i][1];
            double back = 1.0 / rates[i];
            to.get(a).add(b);
            factor.get(a).add(rates[i]);
            to.get(b).add(a);
            factor.get(b).add(back);
        }
        double[] amount = new double[n];
        Arrays.fill(amount, -1.0);
        amount[source] = 1.0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(source);
        while (!queue.isEmpty()) {
            int cur = queue.poll();
            if (cur == target) return amount[cur];
            for (int k = 0; k < to.get(cur).size(); k++) {
                int nxt = to.get(cur).get(k);
                double buys = factor.get(cur).get(k);
                double bought = amount[cur] * buys;
                if (amount[nxt] < 0) {
                    amount[nxt] = bought;
                    queue.add(nxt);
                }
            }
        }
        return -1.0;
    }
}
