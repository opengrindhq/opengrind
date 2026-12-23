class Solution {
    public int minRefuelStops(int target, int startFuel, int[][] stations) {
        // A max-heap: the fuel of the stations passed and not used yet, biggest in front.
        PriorityQueue<Integer> passed = new PriorityQueue<>(Collections.reverseOrder());
        long reach = startFuel;
        int stops = 0;
        for (int i = 0; i <= stations.length; i++) {
            int pos = i < stations.length ? stations[i][0] : target;
            int amount = i < stations.length ? stations[i][1] : 0;
            while (reach < pos) {
                if (passed.isEmpty()) return -1;
                int biggest = passed.poll();
                reach += biggest;
                stops++;
            }
            passed.add(amount);
        }
        return stops;
    }
}
