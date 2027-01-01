class Solution {
    public int[] concatenatedDivisibility(int[] nums, int k) {
        // Sorted first, nextOrder goes from the smallest order to the largest, so the first hit is the answer.
        int[] order = nums.clone();
        Arrays.sort(order);
        do {
            long rem = 0;
            for (int x : order) {
                long shift = 10;
                while (shift <= x) shift *= 10;
                rem = (rem * shift + x) % k;
            }
            if (rem == 0) return order;
        } while (nextOrder(order));
        return new int[0];
    }

    // Turns the order into the next larger one. Returns false when there is none.
    private boolean nextOrder(int[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] >= order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] <= order[i]) j--;
        swap(order, i, j);
        for (int a = i + 1, b = order.length - 1; a < b; a++, b--) swap(order, a, b);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int held = order[a];
        order[a] = order[b];
        order[b] = held;
    }
}
