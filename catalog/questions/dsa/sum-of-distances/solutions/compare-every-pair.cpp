#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> distance(vector<int>& nums) {
        int n = nums.size();
        vector<long long> arr;
        for (int i = 0; i < n; i++) {
            long long total = 0;
            for (int j = 0; j < n; j++) {
                if (nums[j] == nums[i]) total += abs(i - j);  // adds 0 when j is i itself
            }
            arr.push_back(total);
        }
        return arr;
    }
};
