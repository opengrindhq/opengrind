class Solution {
    public long countCommittees(int men, int women) {
        long total = choose3((long) men + women);
        long allMen = choose3(men);
        long allWomen = choose3(women);
        long mixed = total - allMen - allWomen;
        return mixed;
    }

    // Picks in order, divided by the 6 orders each trio comes up in.
    private long choose3(long n) {
        return n * (n - 1) * (n - 2) / 6;
    }
}
