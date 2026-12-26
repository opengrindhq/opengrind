class Solution {
    public int maxRemovableRoads(int n, int[][] roads) {
        int[] shared = new int[n + 1], two = new int[n + 1], four = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            shared[i] = i;
            two[i] = i;
            four[i] = i;
        }
        for (int[] r : roads) {
            int x = r[0], y = r[1], z = r[2];
            if (z == 3) unite(shared, x, y);
            if (z != 2) unite(two, x, y);
            if (z != 1) unite(four, x, y);
        }
        if (countGroups(two, n) > 1 || countGroups(four, n) > 1) return -1;
        int tree = n - 1; // roads that link all n cities for one kind of vehicle
        int apart = countGroups(shared, n); // groups the type 3 roads leave
        int both = n - apart; // type 3 roads that serve both kinds
        int kept = tree + tree - both;
        return roads.length - kept;
    }

    private int findRoot(int[] p, int city) {
        while (p[city] != city) {
            p[city] = p[p[city]];
            city = p[city];
        }
        return city;
    }

    private void unite(int[] p, int a, int b) {
        p[findRoot(p, a)] = findRoot(p, b);
    }

    private int countGroups(int[] p, int n) {
        int c = 0;
        for (int i = 1; i <= n; i++) if (findRoot(p, i) == i) c++;
        return c;
    }
}
