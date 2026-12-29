#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minWindowSum(vector<int>& arr, int k) {
        long long best = LLONG_MAX;
        for (int start = 0; start + k <= (int)arr.size(); start++) {
            long long total = 0;  // every value of this group, from scratch
            for (int j = start; j < start + k; j++) total += arr[j];
            best = min(best, total);
        }
        return best;
    }
};
