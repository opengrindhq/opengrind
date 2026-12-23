class Solution {
    public int twoCitySchedCost(int[][] costs) {
        int n = costs.length / 2;
        // Start with everyone in city B, and note what moving each candidate to city A would add.
        int all_in_b = 0;
        int[] extra = new int[costs.length];
        for (int i = 0; i < costs.length; i++) {
            int a = costs[i][0], b = costs[i][1];
            all_in_b += b;
            extra[i] = a - b;
        }
        // Then make the n cheapest moves.
        int[] cheapest = extra.clone();
        Arrays.sort(cheapest);
        int total = all_in_b;
        for (int i = 0; i < n; i++) {
            int move = cheapest[i];
            total += move;
        }
        return total;
    }
}
