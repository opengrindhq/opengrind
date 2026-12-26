#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> chunkArray(vector<int>& nums, int size) {
        int n = (int)nums.size();
        vector<vector<int>> chunks;
        for (int start = 0; start < n; start += size) {
            // The last chunk may reach past the array, so its end is the length.
            int end = min(start + size, n);
            chunks.emplace_back(nums.begin() + start, nums.begin() + end);
        }
        return chunks;
    }
};
