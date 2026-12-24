class Solution {
    public int maxDistToClosest(int[] seats) {
        int n = seats.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            if (seats[i] == 1) continue;
            int person = -1; // the nearest person found so far
            for (int j = 0; j < n; j++) {
                if (seats[j] == 1 && (person == -1 || Math.abs(i - j) < Math.abs(i - person))) {
                    person = j;
                }
            }
            int nearest = Math.abs(i - person);
            best = Math.max(best, nearest);
        }
        return best;
    }
}
