class Solution {
    private static final String[] COLOURS = {"red", "blue", "green"};

    public int minPaintCost(int[][] costs) {
        int answer = cheapestFrom(costs, 0, -1);  // nothing stands before the first house
        return answer;
    }

    // The least cost of this house and every one after it, when the house before has colour `before`.
    private int cheapestFrom(int[][] costs, int house, int before) {
        int last = costs.length - 1;
        int best = Integer.MAX_VALUE;
        for (int colour = 0; colour < 3; colour++) {
            if (colour == before) continue;
            String choice = COLOURS[colour];  // only for reading along
            int cost = costs[house][colour];
            int rest = house < last ? cheapestFrom(costs, house + 1, colour) : 0;
            best = Math.min(best, cost + rest);
        }
        return best;
    }
}
