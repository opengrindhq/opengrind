class Solution {
    public int findChampion(int n, int[][] edges) {
        int unbeaten = -1, count = 0;
        for (int team = 0; team < n; team++) {
            // Go back over the edges until one names this team as the weaker team.
            boolean isBeaten = false;
            for (int[] edge : edges) {
                if (edge[1] == team) {
                    isBeaten = true;
                    break;
                }
            }
            if (!isBeaten) {
                count++;
                unbeaten = team;
            }
        }
        return count == 1 ? unbeaten : -1;
    }
}
