#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOddSubstrings(string s, int k) {
        vector<int> masks;  // every set of exactly k letters
        for (int m = 0; m < 32; m++) {
            if (__builtin_popcount(m) == k) masks.push_back(m);
        }
        vector<long long> seen(32, 0);  // how many times each running set of odd letters came up
        seen[0] = 1;                    // the empty start: no letter read, none odd
        int cur = 0;                    // one bit per letter: 1 when its count so far is odd
        long long ans = 0;
        for (char ch : s) {
            cur ^= 1 << (ch - 'a');
            long long found = 0;  // earlier sets that differ from this one in exactly k letters
            for (int m : masks) found += seen[cur ^ m];
            ans += found;
            seen[cur]++;
        }
        return ans;
    }
};
