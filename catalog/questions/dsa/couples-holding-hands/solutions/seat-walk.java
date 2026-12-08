class Solution {
    public int minSwapsCouples(int[] row) {
        int n = row.length;
        int[] seatOf = new int[n];
        for (int seat = 0; seat < n; seat++) seatOf[row[seat]] = seat;
        int swaps = 0;
        // The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
        for (int seat = 0; seat < n; seat += 2) {
            int partner = row[seat] ^ 1;
            int where = seatOf[partner];
            if (where != seat + 1) {
                int other = row[seat + 1];
                row[seat + 1] = partner;
                row[where] = other;
                seatOf[partner] = seat + 1;
                seatOf[other] = where;
                swaps++;
            }
        }
        return swaps;
    }
}
