#include <vector>
using namespace std;

class Solution {
public:
    int countSubsets(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(k + 1, 0);
        ways[0] = 1;
        for (int value : arr) {
            for (int total = k; total >= value; total--)
                ways[total] = (ways[total] + ways[total - value]) % MOD;
        }
        return (int)ways[k];
    }
};
