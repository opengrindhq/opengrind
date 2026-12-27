#include <vector>
using namespace std;

class Solution {
public:
    bool isZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> values = nums;
        for (auto& q : queries) {
            int l = q[0], r = q[1];
            for (int i = l; i <= r; i++) {
                if (values[i] > 0) values[i] -= 1;
            }
        }
        for (int v : values) {
            if (v != 0) return false;
        }
        return true;
    }
};
