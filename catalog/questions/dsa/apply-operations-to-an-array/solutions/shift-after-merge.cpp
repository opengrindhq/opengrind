#include <vector>
using namespace std;

class Solution {
public:
    vector<int> applyOperations(vector<int>& nums) {
        vector<int> values = nums;
        int n = values.size();
        for (int i = 0; i < n - 1; i++) {
            int first = values[i], second = values[i + 1];
            if (first == second) {
                values[i] *= 2;
                values[i + 1] = 0;
            }
        }
        vector<int> kept;
        for (int v : values) {
            if (v != 0) kept.push_back(v);
        }
        kept.resize(n, 0);
        return kept;
    }
};
