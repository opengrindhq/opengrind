#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    map<pair<int, int>, long long> price;

    long long bestOf(int h, int w) {
        auto listed = price.find({h, w});
        long long value = listed == price.end() ? 0 : listed->second;  // sold whole, or worth nothing
        // Cut across: a top piece i tall and a bottom piece h - i tall.
        for (int i = 1; i < h; i++) {
            long long first = bestOf(i, w);
            long long second = bestOf(h - i, w);
            long long total = first + second;
            value = max(value, total);
        }
        // Cut down: a left piece j wide and a right piece w - j wide.
        for (int j = 1; j < w; j++) {
            long long first = bestOf(h, j);
            long long second = bestOf(h, w - j);
            long long total = first + second;
            value = max(value, total);
        }
        return value;
    }

public:
    long long sellingWood(int m, int n, vector<vector<int>>& prices) {
        price.clear();
        for (auto& p : prices) price[{p[0], p[1]}] = p[2];
        return bestOf(m, n);
    }
};
