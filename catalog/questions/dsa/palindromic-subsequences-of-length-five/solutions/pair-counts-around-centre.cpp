#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPalindromes(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // before[k][a][b]: pairs of positions i < j < k holding digit a, then digit b.
        vector<array<array<long long, 10>, 10>> before(n);
        long long single[10] = {0};
        array<array<long long, 10>, 10> pair{};
        for (int i = 0; i < n; i++) {
            int d = s[i] - '0';
            before[i] = pair;
            // Every earlier a makes one new pair with this d.
            for (int a = 0; a < 10; a++) pair[a][d] += single[a];
            single[d]++;
        }
        long long total = 0;
        long long singleRight[10] = {0};
        // pairRight[b][a]: pairs of positions after the middle k holding digit b, then digit a.
        array<array<long long, 10>, 10> pairRight{};
        for (int k = n - 1; k >= 0; k--) {
            const auto& left = before[k];
            // The left side reads a then b, so the right side must read b then a.
            long long here = 0;
            for (int a = 0; a < 10; a++)
                for (int b = 0; b < 10; b++)
                    here += left[a][b] * pairRight[b][a];
            total = (total + here) % MOD;
            // The middle moves left, so its digit c now stands before every digit on the right.
            int c = s[k] - '0';
            for (int a = 0; a < 10; a++) pairRight[c][a] += singleRight[a];
            singleRight[c]++;
        }
        return (int)total;
    }
};
