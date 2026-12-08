class Solution {
    public int minRefuelStops(int target, int startFuel, int[][] stations) {
        PriorityQueue<Integer> passed = new PriorityQueue<>(Collections.reverseOrder());
        long reach = startFuel;
        int stops = 0;
        for (int i = 0; i <= stations.length; i++) {
            int pos = i < stations.length ? stations[i][0] : target;
            int amount = i < stations.length ? stations[i][1] : 0;
            while (reach < pos) {
                if (passed.isEmpty()) return -1;
                reach += passed.poll();
                stops++;
            }
            passed.add(amount);
        }
        return stops;
    }
}
