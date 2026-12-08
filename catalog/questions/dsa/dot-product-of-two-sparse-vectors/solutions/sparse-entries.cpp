#include <utility>
#include <vector>
using namespace std;

class SparseVector {
    // Only the nonzero entries are kept, as (position, value) pairs.
    vector<pair<int, int>> entries;

public:
    SparseVector(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++)
            if (nums[i] != 0) entries.push_back({i, nums[i]});
    }

    int dotProduct(vector<int>& vec) {
        int total = 0;
        for (auto& e : entries) total += e.second * vec[e.first];
        return total;
    }
};
