class Solution {
    public int maxProfit(int length, int[] price) {
        int[] best = new int[length + 1];  // best[size] is the most money a rod of `size` inches can make
        for (int size = 1; size <= length; size++) {
            for (int k = 1; k <= size; k++) {  // k is the length of the first piece
                int rest = size - k;
                int first = price[k - 1];
                int total = first + best[rest];  // rest is shorter, so best[rest] is final
                best[size] = Math.max(best[size], total);
            }
        }
        return best[length];
    }
}
