class Solution {
    private static final long MOD = 1000000007L;

    private long derangements(int k) {
        if (k == 0) return 1;
        if (k == 1) return 0;
        // Take item k out and put the item in the last place back where k was. Either no item is in its
        // own place now, or only that one is, and the other k - 2 are not.
        long one_smaller = derangements(k - 1);
        long two_smaller = derangements(k - 2);
        int places = k - 1;  // item k can take any place but its own
        long total = places * (one_smaller + two_smaller) % MOD;
        return total;
    }

    public int countDerangements(int n) {
        return (int) derangements(n);
    }
}
