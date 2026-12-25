class Solution {
    public int findChampion(int n, int[][] edges) {
        boolean[] beaten = new boolean[n];
        for (int[] edge : edges) {
            beaten[edge[1]] = true;
        }
        int unbeaten = -1, count = 0;
        for (int team = 0; team < n; team++) {
            if (!beaten[team]) {
                count++;
                unbeaten = team;
            }
        }
        return count == 1 ? unbeaten : -1;
    }
}
