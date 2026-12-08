#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minWindowSum(vector<int>& arr, int k) {
        long long total = 0;
        for (int i = 0; i < k; i++) total += arr[i];
        long long best = total;
        for (int i = k; i < (int)arr.size(); i++) {
            total += arr[i] - arr[i - k];
            best = min(best, total);
        }
        return best;
    }
};
