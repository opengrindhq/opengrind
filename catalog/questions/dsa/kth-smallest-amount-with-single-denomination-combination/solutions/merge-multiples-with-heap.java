class Solution {
    public long findKthSmallest(int[] coins, int k) {
        // The heap holds the next multiple of each coin, so its smallest entry is the next amount to make.
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int coin : coins) heap.add(new long[]{coin, coin});
        long last = 0;
        int taken = 0;
        while (true) {
            long[] entry = heap.poll();
            long value = entry[0], coin = entry[1];
            long following = value + coin;
            heap.add(new long[]{following, coin});
            if (value != last) {  // an amount two coins share comes out twice in a row
                taken++;
                last = value;
                if (taken == k) return value;
            }
        }
    }
}
