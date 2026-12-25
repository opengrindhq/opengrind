class Solution {
    unordered_map<long long, int> memo{{1, 0}};

    // m is a long long because it can be one more than 2^31 - 1.
    int fewest(long long m) {
        auto found = memo.find(m);
        if (found != memo.end()) {
            return found->second;
        }
        int rest;
        if (m % 2 == 0) {
            rest = fewest(m / 2);
        } else {
            int down = fewest(m - 1);
            int up = fewest(m + 1);
            rest = min(down, up);
        }
        int best = rest + 1;
        memo[m] = best;
        return best;
    }

public:
    int integerReplacement(int n) {
        return fewest(n);
    }
};
