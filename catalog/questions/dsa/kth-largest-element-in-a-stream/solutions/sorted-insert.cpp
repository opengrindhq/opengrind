#include <algorithm>
#include <vector>
using namespace std;

class KthLargest {
    int k;
    vector<int> values;  // smallest first

public:
    KthLargest(int k, vector<int>& nums) : k(k), values(nums) {
        sort(values.begin(), values.end());
    }

    int add(int val) {
        auto at = upper_bound(values.begin(), values.end(), val);
        values.insert(at, val);
        return values[values.size() - k];
    }
};
