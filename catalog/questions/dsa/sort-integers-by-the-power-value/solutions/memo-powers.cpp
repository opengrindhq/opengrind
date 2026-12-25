#include <algorithm>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getKth(int lo, int hi, int k) {
        unordered_map<long long, int> memo;  // the power of each number seen so far
        memo[1] = 0;
        auto power = [&](long long x) {
            // Walk forward until a number with a known power, then fill the path back in.
            vector<long long> path;
            while (!memo.count(x)) {
                path.push_back(x);
                x = x % 2 == 0 ? x / 2 : 3 * x + 1;
            }
            int steps = memo[x];
            for (int i = (int)path.size() - 1; i >= 0; i--) {
                long long y = path[i];
                steps++;
                memo[y] = steps;
            }
            return steps;
        };
        vector<pair<int, int>> items;  // (power, number)
        for (int x = lo; x <= hi; x++) {
            int steps = power(x);
            items.push_back({steps, x});
        }
        sort(items.begin(), items.end());  // by power, then by number
        return items[k - 1].second;
    }
};
