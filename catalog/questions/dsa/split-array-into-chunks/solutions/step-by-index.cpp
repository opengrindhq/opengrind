#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> chunkArray(vector<int>& nums, int size) {
        vector<vector<int>> chunks;
        int n = (int)nums.size();
        for (int start = 0; start < n; start += size) {
            int end = min(start + size, n);
            chunks.emplace_back(nums.begin() + start, nums.begin() + end);
        }
        return chunks;
    }
};
