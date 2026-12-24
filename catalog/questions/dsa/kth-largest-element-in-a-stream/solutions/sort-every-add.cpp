#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class KthLargest {
    int k;
    vector<int> values;

public:
    KthLargest(int k, vector<int>& nums) : k(k), values(nums) {}

    int add(int val) {
        values.push_back(val);
        sort(values.begin(), values.end(), greater<int>());
        return values[k - 1];
    }
};
