import java.util.Arrays;

class Solution {
    public int maxItemsUnderBudget(int[] costs, int[] types, int budget, int fee) {
        int size = 0;
        for (int type : types) {
            if (type == 0) size++;
        }
        int[] zeros = new int[size];
        int next = 0;
        for (int i = 0; i < costs.length; i++) {
            if (types[i] == 0) zeros[next++] = costs[i];
        }
        Arrays.sort(zeros);
        int[] items = costs.clone();
        Arrays.sort(items);
        int room = budget - fee;

        // No type-1 item: only the type-0 items are in play, with the whole budget.
        int without = countWithin(zeros, budget);
        // The fee is paid: any mix of items may be used, with what the fee leaves.
        int paying = room >= 0 ? countWithin(items, room) : 0;
        return Math.max(without, paying);
    }

    private int countWithin(int[] ordered, int limit) {
        int total = 0;
        int count = 0;
        for (int cost : ordered) {
            int after = total + cost; // at most the budget plus one cost, so it fits an int
            if (after > limit) break; // every later item costs at least as much
            total = after;
            count++;
        }
        return count;
    }
}
