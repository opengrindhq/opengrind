class Solution {
public:
    int numOfArrays(int n, int m, int k) {
        return (int)extend(n, m, k, 0, 0, 0);
    }

private:
    static constexpr long long MOD = 1000000007LL;

    long long extend(int n, int m, int k, int placed, int best, int raises) {
        if (placed == n) return raises == k ? 1 : 0;
        long long count = 0;
        for (int value = 1; value <= m; value++) {
            if (value > best) {
                count += extend(n, m, k, placed + 1, value, raises + 1);  // a new best
            } else {
                count += extend(n, m, k, placed + 1, best, raises);  // a tie or smaller: nothing changes
            }
        }
        return count % MOD;
    }
};
