#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSquares(vector<vector<int>>& sizes) {
        const long long MOD = 1000000007LL;
        vector<int> answers;
        for (auto& size : sizes) {
            long long n = size[0], m = size[1];
            long long shorter = min(n, m);
            long long total = 0;
            for (long long k = 1; k <= shorter; k++) {
                long long rows = n - k + 1;
                long long columns = m - k + 1;
                long long places = rows * columns;  // at most 10^18, so it fits in 64 bits
                total = (total + places) % MOD;
            }
            answers.push_back((int)total);
        }
        return answers;
    }
};
