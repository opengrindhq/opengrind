class Solution {
    public int furthestBuilding(int[] heights, int bricks, int ladders) {
        // Min-heap of the climbs currently covered by ladders.
        PriorityQueue<Integer> covered = new PriorityQueue<>();
        for (int i = 0; i + 1 < heights.length; i++) {
            int climb = heights[i + 1] - heights[i];
            if (climb <= 0) continue;
            covered.add(climb);
            if (covered.size() > ladders) {
                int smallest = covered.poll();
                bricks -= smallest; // it gives up its ladder
                if (bricks < 0) return i;
            }
        }
        return heights.length - 1;
    }
}
