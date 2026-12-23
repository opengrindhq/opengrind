class Solution {
    public int maxProfit(int length, int[] price) {
        return sell(price, length);
    }

    // The most money a rod of `size` inches can make.
    private int sell(int[] price, int size) {
        if (size == 0) {
            return 0;
        }
        int most = 0;
        for (int k = 1; k <= size; k++) {  // k is the length of the first piece
            int rest = size - k;
            int first = price[k - 1];
            int after = sell(price, rest);  // the most the rest can make
            int total = first + after;
            most = Math.max(most, total);
        }
        return most;
    }
}
