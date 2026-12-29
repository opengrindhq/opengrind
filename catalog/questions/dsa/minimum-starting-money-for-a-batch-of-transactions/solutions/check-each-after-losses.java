class Solution {
    public long startingMoney(int[][] transactions) {
        int n = transactions.length;
        int[] losses = new int[n];
        for (int i = 0; i < n; i++) losses[i] = Math.max(0, transactions[i][0] - transactions[i][1]);
        long most = 0;
        for (int i = 0; i < n; i++) {
            long lostBefore = 0; // every other loss, all of them before transaction i
            for (int j = 0; j < n; j++) {
                if (j != i) lostBefore += losses[j];
            }
            int cost = transactions[i][0];
            long need = lostBefore + cost;
            most = Math.max(most, need);
        }
        return most;
    }
}
