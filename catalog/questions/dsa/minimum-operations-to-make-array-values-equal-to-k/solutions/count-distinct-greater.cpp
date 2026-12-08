#include <vector>
#include <unordered_set>

using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        unordered_set<int> greaterVals;
        for (int x : nums) {
            if (x < k) {
                return -1;
            }
            if (x > k) {
                greaterVals.insert(x);
            }
        }
        return greaterVals.size();
    }
};
