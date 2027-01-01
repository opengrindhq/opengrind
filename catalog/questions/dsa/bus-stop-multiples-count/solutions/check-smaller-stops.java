class Solution {
    public int[] countBuses(int[] stops) {
        int[] starts = new int[stops.length];
        for (int stop = 1; stop <= stops.length; stop++) {
            int here = stops[stop - 1];
            int taken = 0; // buses here that started at a smaller stop
            for (int earlier = 1; earlier < stop; earlier++) {
                if (stop % earlier == 0) taken += starts[earlier - 1];
            }
            starts[stop - 1] = here - taken;
        }
        return starts;
    }
}
