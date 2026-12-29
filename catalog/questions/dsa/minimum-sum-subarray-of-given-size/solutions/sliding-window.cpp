#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minWindowSum(vector<int>& arr, int k) {
        long long first = 0;  // the only group added up in full
        for (int j = 0; j < k; j++) first += arr[j];
        long long total = first;
        long long best = first;
        for (int i = k; i < (int)arr.size(); i++) {
            int entering = arr[i];
            int leaving = arr[i - k];
            total += entering - leaving;
            best = min(best, total);
        }
        return best;
    }
};
