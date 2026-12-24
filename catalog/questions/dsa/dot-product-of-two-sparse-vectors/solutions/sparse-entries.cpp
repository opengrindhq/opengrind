#include <utility>
#include <vector>
using namespace std;

class SparseVector {
    // Only the nonzero entries are kept, as (position, value) pairs.
    vector<pair<int, int>> entries;

public:
    SparseVector(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            if (x != 0) entries.push_back({i, x});
        }
    }

    int dotProduct(vector<int>& vec) {
        int total = 0;
        for (auto& [i, x] : entries) {
            int other = vec[i];  // the entry at the same position
            int product = x * other;
            total += product;
        }
        return total;
    }
};
