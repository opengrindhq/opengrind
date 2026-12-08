class Solution {
    public int countPathToTarget(int[] parents, int target) {
        int count = 1;
        int node = target;
        while (parents[node] != -1) {
            count++;
            node = parents[node];
        }
        return count;
    }
}
