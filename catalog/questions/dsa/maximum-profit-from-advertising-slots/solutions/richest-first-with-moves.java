class Solution {
    public int maxProfit(int slots, int[] payments, int[][] requests) {
        int[] owner = new int[slots];
        Arrays.fill(owner, -1);
        Integer[] order = new Integer[payments.length];
        for (int i = 0; i < order.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> payments[b] - payments[a]);
        int total = 0;
        for (int company : order) {
            boolean[] tried = new boolean[slots];
            if (place(company, requests, owner, tried)) {
                total += payments[company];
            }
        }
        return total;
    }

    private boolean place(int company, int[][] requests, int[] owner, boolean[] tried) {
        for (int slot : requests[company]) {
            if (tried[slot]) continue;
            tried[slot] = true;
            if (owner[slot] == -1 || place(owner[slot], requests, owner, tried)) {
                owner[slot] = company;
                return true;
            }
        }
        return false;
    }
}
