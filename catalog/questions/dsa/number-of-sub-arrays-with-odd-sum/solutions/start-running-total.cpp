#include <vector>
using namespace std;

class Solution {
public:
    int numOfSubarrays(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        long long count = 0;
        int n = (int)arr.size();
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += arr[end];
                if (total % 2 == 1) {
                    count++;
                }
            }
        }
        return (int)(count % MOD);
    }
};
