class Solution {
    public int getNumberOfBacklogOrders(int[][] orders) {
        final long MOD = 1000000007L;
        long[] amount = new long[orders.length];
        int batches = 0;
        // Each heap entry is {price, batch index}.
        PriorityQueue<int[]> buy = new PriorityQueue<>((a, b) -> b[0] - a[0]);
        PriorityQueue<int[]> sell = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        for (int[] o : orders) {
            int price = o[0];
            long count = o[1];
            if (o[2] == 0) {
                while (count > 0 && !sell.isEmpty() && sell.peek()[0] <= price) {
                    int i = sell.peek()[1];
                    long take = Math.min(count, amount[i]);
                    count -= take;
                    amount[i] -= take;
                    if (amount[i] == 0) sell.poll();
                }
                if (count > 0) {
                    amount[batches] = count;
                    buy.add(new int[]{price, batches});
                    batches++;
                }
            } else {
                while (count > 0 && !buy.isEmpty() && buy.peek()[0] >= price) {
                    int i = buy.peek()[1];
                    long take = Math.min(count, amount[i]);
                    count -= take;
                    amount[i] -= take;
                    if (amount[i] == 0) buy.poll();
                }
                if (count > 0) {
                    amount[batches] = count;
                    sell.add(new int[]{price, batches});
                    batches++;
                }
            }
        }
        long total = 0;
        for (int i = 0; i < batches; i++) total += amount[i];
        return (int) (total % MOD);
    }
}
