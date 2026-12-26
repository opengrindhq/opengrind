#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    long long maximumImportance(int n, vector<vector<int>>& roads) {
        vector<int> values(n);
        iota(values.begin(), values.end(), 1);
        long long best = 0;
        do {
            long long total = 0;
            for (auto& road : roads) total += values[road[0]] + values[road[1]];
            best = max(best, total);
        } while (next_permutation(values.begin(), values.end()));
        return best;
    }
};
