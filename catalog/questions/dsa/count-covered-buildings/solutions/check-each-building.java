class Solution {
    public int countCovered(int n, int[] xs, int[] ys) {
        int count = 0;
        for (int i = 0; i < xs.length; i++) {
            int x = xs[i], y = ys[i];
            boolean west = false, east = false, south = false, north = false;
            for (int j = 0; j < xs.length; j++) {
                if (j == i) continue;
                if (ys[j] == y) {
                    if (xs[j] < x) west = true;
                    else east = true;
                } else if (xs[j] == x) {
                    if (ys[j] < y) south = true;
                    else north = true;
                }
            }
            if (west && east && south && north) count++;
        }
        return count;
    }
}
