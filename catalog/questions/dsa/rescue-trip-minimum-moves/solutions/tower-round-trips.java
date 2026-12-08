class Solution {
    public int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, int[] peopleRow, int[] peopleCol) {
        int total = 0;
        int bestExtra = Integer.MAX_VALUE;
        for (int i = 0; i < peopleRow.length; i++) {
            int toTower = Math.abs(peopleRow[i] - towerRow) + Math.abs(peopleCol[i] - towerCol);
            int fromStart = Math.abs(peopleRow[i] - startRow) + Math.abs(peopleCol[i] - startCol);
            total += 2 * toTower;
            bestExtra = Math.min(bestExtra, fromStart - toTower);
        }
        return total + bestExtra;
    }
}
