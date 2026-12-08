class Solution {
    public long countCommittees(int men, int women) {
        return choose3((long) men + women) - choose3(men) - choose3(women);
    }

    private long choose3(long n) {
        return n * (n - 1) * (n - 2) / 6;
    }
}
