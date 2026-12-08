#include <vector>
using namespace std;

class Solution {
public:
    int numWays(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        vector<int> ones;
        for (int i = 0; i < n; i++) {
            if (s[i] == '1') ones.push_back(i);
        }
        int k = ones.size();
        if (k % 3 != 0) return 0;
        if (k == 0) return (int)(((long long)(n - 1) * (n - 2) / 2) % MOD);
        int share = k / 3;
        long long first = ones[share] - ones[share - 1];
        long long second = ones[2 * share] - ones[2 * share - 1];
        return (int)(first * second % MOD);
    }
};
