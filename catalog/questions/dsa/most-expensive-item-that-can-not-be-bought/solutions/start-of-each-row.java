class Solution {
    public int largestUnbuyablePrice(int first, int second) {
        int[] starts = new int[first];
        for (int copies = 1; copies < first; copies++) {
            int price = copies * second;
            int row = price % first;
            starts[row] = price;
        }
        int latest = 0;
        for (int start : starts) latest = Math.max(latest, start);
        return latest - first;
    }
}
