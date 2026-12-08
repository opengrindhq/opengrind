#include <vector>
using namespace std;

class Solution {
public:
    vector<int> applyOperations(vector<int>& nums) {
        int n = nums.size();
        vector<int> values = nums;
        for (int i = 0; i + 1 < n; i++) {
            if (values[i] == values[i + 1]) {
                values[i] *= 2;
                values[i + 1] = 0;
            }
        }
        vector<int> result;
        for (int v : values) {
            if (v != 0) result.push_back(v);
        }
        result.resize(n, 0);
        return result;
    }
};
