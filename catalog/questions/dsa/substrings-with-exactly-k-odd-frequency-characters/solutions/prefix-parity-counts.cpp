#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOddSubstrings(string s, int k) {
        vector<int> masks;
        for (int m = 0; m < 32; m++) {
            if (__builtin_popcount(m) == k) masks.push_back(m);
        }
        vector<long long> seen(32, 0);
        seen[0] = 1;
        int cur = 0;
        long long ans = 0;
        for (char ch : s) {
            cur ^= 1 << (ch - 'a');
            for (int m : masks) ans += seen[cur ^ m];
            seen[cur]++;
        }
        return ans;
    }
};
