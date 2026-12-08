class Solution {
    public int digitCubeTotal(int[][] matrix) {
        int total = 0;
        boolean found = false;
        for (int i = 0; i < matrix.length; i++) {
            for (int j = 0; j < matrix[i].length; j++) {
                int value = matrix[i][j];
                long cubes = 0;
                for (int t = value; t > 0; t /= 10) {
                    int d = t % 10;
                    cubes += (long) d * d * d;
                }
                if (cubes == value) {
                    total += i * i + j * j;
                    found = true;
                }
            }
        }
        return found ? total : -1;
    }
}
