#include <string>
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
        // Any two of the n - 1 places between neighbours work.
        if (k == 0) return (int)(((long long)(n - 1) * (n - 2) / 2) % MOD);
        int share = k / 3;
        // Where the first piece's last one is, where the middle piece's ones start and end, and where the last piece's start.
        int end1 = ones[share - 1], start2 = ones[share];
        int end2 = ones[2 * share - 1], start3 = ones[2 * share];
        // A cut can fall right after the last one of a piece, or after any zero before the next one.
        long long first = start2 - end1;
        long long second = start3 - end2;
        long long ways = first * second % MOD;
        return (int)ways;
    }
};
