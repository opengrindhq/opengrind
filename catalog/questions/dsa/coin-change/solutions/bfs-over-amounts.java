class Solution {
    public int coinChange(int[] coins, int amount) {
        if (amount == 0) {
            return 0;
        }
        boolean[] seen = new boolean[amount + 1];
        seen[amount] = true;
        java.util.ArrayDeque<Integer> waiting = new java.util.ArrayDeque<>();
        waiting.add(amount);
        int used = 0;
        while (!waiting.isEmpty()) {
            used++;
            for (int k = waiting.size(); k > 0; k--) {
                int rest = waiting.poll();
                for (int coin : coins) {
                    // coin <= rest first, so rest - coin never goes negative.
                    if (coin > rest) {
                        continue;
                    }
                    int left = rest - coin;
                    if (left == 0) {
                        return used;
                    }
                    if (!seen[left]) {
                        seen[left] = true;
                        waiting.add(left);
                    }
                }
            }
        }
        return -1;
    }
}
