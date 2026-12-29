class Solution {
    public int findChampion(int[][] grid) {
        int champion = 0;
        for (int team = 1; team < grid.length; team++) {
            // One cell settles this game, and the weaker of the two teams is out.
            int wins = grid[team][champion];
            if (wins == 1) champion = team;
        }
        return champion;
    }
}
