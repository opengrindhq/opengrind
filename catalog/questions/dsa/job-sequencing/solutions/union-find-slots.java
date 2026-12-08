import java.util.Arrays;

class Solution {
    public int[] jobSequencing(int[][] jobs) {
        int n = jobs.length;
        int[][] ordered = jobs.clone();
        Arrays.sort(ordered, (x, y) -> y[2] - x[2]);
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int count = 0, total = 0;
        for (int[] job : ordered) {
            int slot = find(parent, Math.min(job[1], n));
            if (slot > 0) {
                parent[slot] = slot - 1;
                count++;
                total += job[2];
            }
        }
        return new int[] {count, total};
    }

    private int find(int[] parent, int s) {
        while (parent[s] != s) {
            parent[s] = parent[parent[s]];
            s = parent[s];
        }
        return s;
    }
}
