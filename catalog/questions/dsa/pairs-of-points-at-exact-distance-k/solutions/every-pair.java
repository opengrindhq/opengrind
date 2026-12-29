class Solution {
    public int countPairs(int[][] coordinates, int k) {
        int total = 0;
        for (int i = 0; i < coordinates.length - 1; i++) {
            int x1 = coordinates[i][0], y1 = coordinates[i][1];
            for (int j = i + 1; j < coordinates.length; j++) {
                int x2 = coordinates[j][0], y2 = coordinates[j][1];
                int xPart = x1 ^ x2;
                int yPart = y1 ^ y2;
                int distance = xPart + yPart;
                if (distance == k) total++;
            }
        }
        return total;
    }
}
