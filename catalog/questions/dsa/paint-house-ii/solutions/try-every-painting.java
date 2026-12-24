class Solution {
    public int minPaintCost(int[][] costs) {
        return cheapestFrom(costs, 0, -1);  // nothing stands before the first house
    }

    // The least cost of this house and every one after it, when the house before has color `before`.
    private int cheapestFrom(int[][] costs, int house, int before) {
        int k = costs[0].length;
        int last = costs.length - 1;
        int answer = Integer.MAX_VALUE;
        for (int color = 0; color < k; color++) {
            if (color == before) continue;
            int rest = house < last ? cheapestFrom(costs, house + 1, color) : 0;
            answer = Math.min(answer, costs[house][color] + rest);
        }
        return answer;
    }
}
