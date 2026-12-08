class Solution {
    public boolean checkTwoChessboards(String coordinate1, String coordinate2) {
        return shade(coordinate1) == shade(coordinate2);
    }

    private int shade(String square) {
        int column = square.charAt(0) - 'a' + 1;
        int row = square.charAt(1) - '0';
        return (column + row) % 2;
    }
}
