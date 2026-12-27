#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> topKStream(vector<int>& nums, int k) {
        vector<vector<int>> out;
        for (size_t end = 1; end <= nums.size(); end++) {
            unordered_map<int, int> counts;
            for (size_t i = 0; i < end; i++) counts[nums[i]]++;
            vector<int> ranked;
            for (auto& entry : counts) ranked.push_back(entry.first);
            sort(ranked.begin(), ranked.end(), [&](int a, int b) {
                int countA = counts[a], countB = counts[b];
                return countA != countB ? countA > countB : a < b;
            });
            if ((int)ranked.size() > k) ranked.resize(k);
            out.push_back(ranked);
        }
        return out;
    }
};
