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
            for (long long p : powers) {
                if (p > s) break;
                auto it = seen.find(s - p);
                if (it != seen.end())
                    for (int i : it->second) result.push_back({i, j - 1});
            }
            seen[s].push_back(j);
        }
        sort(result.begin(), result.end());
        return result;
    }
};
