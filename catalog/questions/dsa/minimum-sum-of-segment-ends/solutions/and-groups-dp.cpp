#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSegmentEndSum(vector<int>& nums, vector<int>& targets) {
        const long long INF = 1LL << 60;
        int n = nums.size();
        vector<long long> before(n + 1, INF);
        before[0] = 0;
        for (int t : targets) {
            vector<long long> after(n + 1, INF);
            map<int, long long> leastByAnd;
            for (int i = 0; i < n; i++) {
                int x = nums[i];
                map<int, long long> extended;
                for (const auto& entry : leastByAnd) {
                    int key = entry.first & x;
                    auto it = extended.find(key);
                    if (it == extended.end() || entry.second < it->second) extended[key] = entry.second;
                }
                if (before[i] < INF) {
                    auto it = extended.find(x);
                    if (it == extended.end() || before[i] < it->second) extended[x] = before[i];
                }
                leastByAnd = extended;
                auto found = leastByAnd.find(t);
                if (found != leastByAnd.end()) after[i + 1] = found->second + x;
            }
            before = after;
        }
        return before[n] < INF ? (int)before[n] : -1;
    }
};
