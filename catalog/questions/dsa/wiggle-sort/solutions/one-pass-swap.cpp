#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> wiggleSort(vector<int>& nums) {
        vector<int> out = nums;
        for (size_t i = 0; i + 1 < out.size(); i++) {
            bool up = i % 2 == 0;
            if ((up && out[i] > out[i + 1]) || (!up && out[i] < out[i + 1])) {
                swap(out[i], out[i + 1]);
            }
        }
        return out;
    }
};
