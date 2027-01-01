class Solution {
    public int minimumBoxes(int[] apple, int[] capacity) {
        long need = 0;
        for (int a : apple) need += a;
        int m = capacity.length;
        for (int count = 1; count <= m; count++) {
            int[] group = new int[count];
            for (int box = 0; box < count; box++) group[box] = box;
            do {
                long held = 0;
                for (int box : group) held += capacity[box];
                if (held >= need) return count;
            } while (nextGroup(group, m));
        }
        return m;
    }

    // Moves group on to the next choice of the same number of boxes, or returns false after the last one.
    private boolean nextGroup(int[] group, int m) {
        int count = group.length;
        int i = count - 1;
        while (i >= 0 && group[i] == m - count + i) i--;
        if (i < 0) return false;
        group[i]++;
        for (int j = i + 1; j < count; j++) group[j] = group[j - 1] + 1;
        return true;
    }
}
