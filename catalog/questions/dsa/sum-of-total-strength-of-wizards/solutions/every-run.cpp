#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int totalStrength(vector<int>& strength) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        int n = strength.size();
        for (int start = 0; start < n; start++) {
            long long weakest = strength[start];
            long long runSum = 0;
            for (int end = start; end < n; end++) {
                runSum = (runSum + strength[end]) % MOD;
                weakest = min(weakest, (long long)strength[end]);
                long long score = weakest * runSum % MOD;
                total = (total + score) % MOD;
            }
        }
        return (int)total;
    }
};
