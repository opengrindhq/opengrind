#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topKFrequent(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        vector<int> ranked;
        for (auto& entry : counts) ranked.push_back(entry.first);
        sort(ranked.begin(), ranked.end(), [&](int a, int b) { return counts[a] > counts[b]; });
        return vector<int>(ranked.begin(), ranked.begin() + k);
    }
};
