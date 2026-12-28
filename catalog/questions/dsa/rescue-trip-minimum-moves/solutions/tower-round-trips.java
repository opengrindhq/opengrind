class Solution {
    public int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, int[] peopleRow, int[] peopleCol) {
        int total = 0;
        int bestExtra = Integer.MAX_VALUE;
        for (int i = 0; i < peopleRow.length; i++) {
            int r = peopleRow[i], c = peopleCol[i];
            int toTower = Math.abs(r - towerRow) + Math.abs(c - towerCol);
            int fromStart = Math.abs(r - startRow) + Math.abs(c - startCol);
            int roundTrip = 2 * toTower;
            total += roundTrip;
            // What it costs to fetch this person first: the walk out begins at the start cell.
            int extra = fromStart - toTower;
            bestExtra = Math.min(bestExtra, extra);
        }
        return total + bestExtra;
    }
}
