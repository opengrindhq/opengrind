class Solution {
    public int minPaintCost(int[][] costs) {
        int answer = cheapestFrom(costs, 0, -1);  // nothing stands before the first house
        return answer;
    }

    // The least cost of this house and every one after it, when the house before has color `before`.
    private int cheapestFrom(int[][] costs, int house, int before) {
        int k = costs[0].length;
        int last = costs.length - 1;
        int best = Integer.MAX_VALUE;
        if (house == last) {
            for (int color = 0; color < k; color++)
                if (color != before) best = Math.min(best, costs[house][color]);
            return best;
        }
        for (int color = 0; color < k; color++) {
            if (color == before) continue;
            int rest = cheapestFrom(costs, house + 1, color);
            int total = costs[house][color] + rest;
            best = Math.min(best, total);
        }
        return best;
    }
}
