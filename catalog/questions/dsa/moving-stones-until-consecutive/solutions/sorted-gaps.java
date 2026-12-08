class Solution {
    public int[] numMovesStones(int a, int b, int c) {
        int[] v = {a, b, c};
        Arrays.sort(v);
        int x = v[0], y = v[1], z = v[2];
        int most = z - x - 2;
        int least;
        if (z - x == 2) {
            least = 0;
        } else if (y - x <= 2 || z - y <= 2) {
            least = 1;
        } else {
            least = 2;
        }
        return new int[] {least, most};
    }
}
