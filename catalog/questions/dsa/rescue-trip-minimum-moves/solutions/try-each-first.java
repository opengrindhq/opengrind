class Solution {
    public int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, int[] peopleRow, int[] peopleCol) {
        int best = Integer.MAX_VALUE;
        for (int first = 0; first < peopleRow.length; first++) {
            int r = peopleRow[first], c = peopleCol[first];
            // Only the first trip walks out from the start cell.
            int out = Math.abs(r - startRow) + Math.abs(c - startCol);
            int back = Math.abs(r - towerRow) + Math.abs(c - towerCol);
            int firstTrip = out + back;
            int[] trips = new int[peopleRow.length];
            for (int i = 0; i < peopleRow.length; i++) {
                int toTower = Math.abs(peopleRow[i] - towerRow) + Math.abs(peopleCol[i] - towerCol);
                trips[i] = i == first ? firstTrip : 2 * toTower;
            }
            int walked = 0;
            for (int trip : trips) walked += trip;
            best = Math.min(best, walked);
        }
        return best;
    }
}
