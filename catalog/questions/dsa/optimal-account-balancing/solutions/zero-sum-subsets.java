class Solution {
    public int minTransactions(int[][] transactions) {
        int[] balance = new int[12];
        for (int[] t : transactions) {
            balance[t[0]] -= t[2];
            balance[t[1]] += t[2];
        }
        List<Integer> debts = new ArrayList<>();
        for (int b : balance)
            if (b != 0) debts.add(b);
        int k = debts.size();
        int size = 1 << k;
        int everyone = size - 1;
        int[] total = new int[size];
        int[] best = new int[size];
        for (int mask = 1; mask < size; mask++) {
            int low = mask & -mask;
            total[mask] = total[mask ^ low] + debts.get(Integer.numberOfTrailingZeros(low));
        }
        for (int mask = 1; mask < size; mask++) {
            for (int i = 0; i < k; i++)
                if ((mask >> i & 1) == 1) {
                    int smaller = mask ^ (1 << i);
                    if (best[smaller] > best[mask]) best[mask] = best[smaller];
                }
            if (total[mask] == 0) best[mask]++;
        }
        return k - best[everyone];
    }
}
