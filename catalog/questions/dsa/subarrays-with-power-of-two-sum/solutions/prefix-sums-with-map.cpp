#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> powerOfTwoSubarrays(vector<int>& nums) {
        vector<long long> prefix(1, 0);
        for (int x : nums) prefix.push_back(prefix.back() + x);
        long long total = prefix.back();
        vector<long long> powers;
        for (long long p = 1; p <= total; p *= 2) powers.push_back(p);
        unordered_map<long long, vector<int>> seen;
        seen[0].push_back(0);
        vector<vector<int>> result;
        for (int j = 1; j < (int)prefix.size(); j++) {
            long long s = prefix[j];
            int end = j - 1;
            for (long long p : powers) {
                if (p > s) break;
                long long need = s - p;
                auto starts = seen.find(need);
                if (starts != seen.end())
                    for (int start : starts->second) result.push_back({start, end});
            }
            seen[s].push_back(j);
        }
        sort(result.begin(), result.end());
        return result;
    }
};
