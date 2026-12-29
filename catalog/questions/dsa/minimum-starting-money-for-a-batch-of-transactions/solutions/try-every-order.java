class Solution {
    private int[][] transactions;
    private int[][] order;
    private boolean[] used;
    private long most = 0;

    public long startingMoney(int[][] transactions) {
        this.transactions = transactions;
        order = new int[transactions.length][];
        used = new boolean[transactions.length];
        place(0);
        return most;
    }

    private void place(int spot) {
        if (spot == transactions.length) {
            most = Math.max(most, needed());
            return;
        }
        for (int i = 0; i < transactions.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            order[spot] = transactions[i];
            place(spot + 1);
            used[i] = false;
        }
    }

    private long needed() {
        long[] before = new long[order.length]; // how far down the money is before each transaction; negative means up
        long[] starts = new long[order.length]; // the starting money each transaction asks for
        long down = 0;
        long need = 0;
        for (int k = 0; k < order.length; k++) {
            int cost = order[k][0], cashback = order[k][1];
            before[k] = down;
            starts[k] = down + cost;
            down += cost - cashback;
            need = Math.max(need, starts[k]);
        }
        return need;
    }
}
