#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> chunkArray(vector<int>& nums, int size) {
        vector<int> rest(nums);
        vector<vector<int>> chunks;
        while (!rest.empty()) {
            int end = min(size, (int)rest.size());
            chunks.emplace_back(rest.begin(), rest.begin() + end);
            // Copies everything that is left, every time.
            rest = vector<int>(rest.begin() + end, rest.end());
        }
        return chunks;
    }
};
