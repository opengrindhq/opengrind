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
        vector<vector<int>> buckets(nums.size() + 1);
        for (auto& entry : counts) {
            int value = entry.first, count = entry.second;
            buckets[count].push_back(value);
        }
        vector<int> result;
        for (int count = (int)nums.size(); count >= 1 && (int)result.size() < k; count--) {
            for (int value : buckets[count]) {
                if ((int)result.size() < k) result.push_back(value);
            }
        }
        return result;
    }
};
