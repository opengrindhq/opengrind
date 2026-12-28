#include <vector>
using namespace std;

class Solution {
public:
    bool hasWindowWithSum(vector<int>& arr, int k, int target) {
        for (int start = 0; start + k <= (int)arr.size(); start++) {
            long long total = 0;  // every number of this run, from scratch
            for (int i = start; i < start + k; i++) total += arr[i];
            if (total == target) return true;
        }
        return false;
    }
};
