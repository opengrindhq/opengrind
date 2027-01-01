class Solution {
    public int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        int[] costs = {costOne, costTwo, costThree};
        int total = cheapestFrom(0, false, stairs, costs);  // from the ground, any jump may come first
        return total;
    }

    // The least cost from this stair to the top. afterLong: the jump that landed here was long.
    private int cheapestFrom(int stair, boolean afterLong, int stairs, int[] costs) {
        if (stair >= stairs) return 0;
        List<Integer> ways = new ArrayList<>();
        for (int jump = 1; jump <= 3; jump++) {
            if (stair + jump > stairs) continue;  // it would overshoot the top
            if (jump > 1 && afterLong) continue;  // two long jumps in a row
            int rest = cheapestFrom(stair + jump, jump > 1, stairs, costs);
            ways.add(costs[jump - 1] + rest);
        }
        int answer = Collections.min(ways);
        return answer;
    }
}
