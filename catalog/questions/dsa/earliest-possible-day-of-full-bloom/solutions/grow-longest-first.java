class Solution {
    public int earliestFullBloom(int[] plantTime, int[] growTime) {
        Integer[] order = new Integer[plantTime.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> growTime[y] - growTime[x]);
        int day = 0, best = 0;
        for (int i : order) {
            day += plantTime[i];
            int bloom = day + growTime[i];
            best = Math.max(best, bloom);
        }
        return best;
    }
}
