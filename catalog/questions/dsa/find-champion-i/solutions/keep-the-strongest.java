class Solution {
    public int findChampion(int[][] grid) {
        int champion = 0;
        for (int team = 1; team < grid.length; team++) {
            if (grid[team][champion] == 1) champion = team;
        }
        return champion;
    }
}
