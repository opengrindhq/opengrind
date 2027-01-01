class Solution {
    public int minimumCost(int[] cost) {
        int[] ordered = cost.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int total = 0;
        for (int i = 0; i < n; i++) {
            int price = ordered[i];
            // The sort is lowest first, so count from the other end.
            int spot = (n - 1 - i) % 3;  // its place in the deal: 0 and 1 are paid for, 2 is free
            if (spot != 2) {
                total += price;
            }
        }
        return total;
    }
}
