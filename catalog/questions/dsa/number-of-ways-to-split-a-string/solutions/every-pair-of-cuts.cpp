#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numWays(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        long long count = 0;
        // cut1 is the position the first cut falls right after, and cut2 the same for the second cut.
        for (int cut1 = 0; cut1 < n - 2; cut1++) {
            auto left = std::count(s.begin(), s.begin() + cut1 + 1, '1');
            vector<int> works;
            for (int cut2 = cut1 + 1; cut2 < n - 1; cut2++) {
                auto middle = std::count(s.begin() + cut1 + 1, s.begin() + cut2 + 1, '1');
                auto right = std::count(s.begin() + cut2 + 1, s.end(), '1');
                if (middle == left && right == left) works.push_back(cut2);
            }
            count += works.size();
        }
        return (int)(count % MOD);
    }
};
