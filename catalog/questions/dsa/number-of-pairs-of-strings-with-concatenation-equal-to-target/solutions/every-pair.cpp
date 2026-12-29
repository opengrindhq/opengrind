#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfPairs(vector<string>& nums, string target) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i != j) {
                    string joined = nums[i] + nums[j];
                    if (joined == target) total++;
                }
            }
        }
        return total;
    }
};
