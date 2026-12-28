class Solution {
    public int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, int[] peopleRow, int[] peopleCol) {
        int best = Integer.MAX_VALUE;
        for (int first = 0; first < peopleRow.length; first++) {
            int[] trips = new int[peopleRow.length];
            for (int i = 0; i < peopleRow.length; i++) {
                int r = peopleRow[i], c = peopleCol[i];
                int back = Math.abs(r - towerRow) + Math.abs(c - towerCol);
                // Only the first trip walks out from the start cell.
                int out = i == first ? Math.abs(r - startRow) + Math.abs(c - startCol) : back;
                trips[i] = out + back;
            }
            int walked = 0;
            for (int trip : trips) walked += trip;
            best = Math.min(best, walked);
        }
        return best;
    }
}
