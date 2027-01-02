#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    const int unreachable = INT_MAX;
    int fewest = unreachable;
    vector<int> B;

    bool rises() {
        for (size_t i = 1; i < B.size(); i++) {
            if (B[i - 1] >= B[i]) return false;
        }
        return true;
    }

    void build(const vector<int>& a, size_t i, int moves) {
        if (i == a.size()) {
            bool rising = rises();
            if (rising) fewest = min(fewest, moves);
            return;
        }
        const pair<int, int> options[] = {{-a[i], 1}, {0, 0}, {a[i], 1}};
        for (auto [value, cost] : options) {
            B[i] = value;
            build(a, i + 1, moves + cost);
        }
    }

public:
    int minMoves(vector<int>& a) {
        B.assign(a.size(), 0);
        build(a, 0, 0);
        return fewest == unreachable ? -1 : fewest;
    }
};
