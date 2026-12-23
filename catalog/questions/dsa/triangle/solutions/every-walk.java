class Solution {
    private int[][] triangle;

    public int minimumTotal(int[][] triangle) {
        this.triangle = triangle;
        int answer = walk(0, 0);
        return answer;
    }

    // The smallest total from this number down to the bottom row.
    private int walk(int row, int col) {
        if (row == triangle.length) return 0;  // past the bottom row: nothing left to add
        int number = triangle[row][col];
        int below = walk(row + 1, col);
        int right = walk(row + 1, col + 1);
        int smaller = Math.min(below, right);
        int total = number + smaller;
        return total;
    }
}
