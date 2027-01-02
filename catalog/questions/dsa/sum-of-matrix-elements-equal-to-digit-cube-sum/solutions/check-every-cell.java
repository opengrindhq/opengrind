class Solution {
    public int digitCubeTotal(int[][] matrix) {
        int total = 0;
        boolean found = false;
        for (int i = 0; i < matrix.length; i++) {
            for (int j = 0; j < matrix[i].length; j++) {
                int value = matrix[i][j];
                long cubes = 0;
                for (int rest = value; rest > 0; rest /= 10) {
                    int digit = rest % 10;
                    int cube = digit * digit * digit;
                    cubes += cube;
                }
                if (cubes == value) {
                    int added = i * i + j * j;
                    total += added;
                    found = true;
                }
            }
        }
        return found ? total : -1;
    }
}
