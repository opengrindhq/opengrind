#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmaller(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> counts;
        for (int i = 0; i < n; i++) {
            int smaller = 0;
            for (int j = i + 1; j < n; j++) {
                int later = nums[j];
                if (later < nums[i]) {
                    smaller++;
                }
            }
            counts.push_back(smaller);
        }
        return counts;
    }
};
