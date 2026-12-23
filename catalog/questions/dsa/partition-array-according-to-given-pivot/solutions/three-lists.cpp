#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pivotArray(vector<int>& nums, int pivot) {
        vector<int> smaller, equal, larger;
        for (int x : nums) {
            if (x < pivot) {
                smaller.push_back(x);
            } else if (x == pivot) {
                equal.push_back(x);
            } else {
                larger.push_back(x);
            }
        }
        vector<int> result = smaller;
        result.insert(result.end(), equal.begin(), equal.end());
        result.insert(result.end(), larger.begin(), larger.end());
        return result;
    }
};
