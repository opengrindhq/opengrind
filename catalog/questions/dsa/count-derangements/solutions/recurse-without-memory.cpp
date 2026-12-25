class Solution {
    static constexpr long long MOD = 1000000007LL;

    long long derangements(int k) {
        if (k == 0) return 1;
        if (k == 1) return 0;
        // Take item k out and put the item in the last place back where k was. Either no item is in its
        // own place now, or only that one is, and the other k - 2 are not.
        long long one_smaller = derangements(k - 1);
        long long two_smaller = derangements(k - 2);
        int places = k - 1;  // item k can take any place but its own
        long long total = places * (one_smaller + two_smaller) % MOD;
        return total;
    }

public:
    int countDerangements(int n) {
        return (int)derangements(n);
    }
};
