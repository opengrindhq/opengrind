#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPalindromes(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // before[k][a][b]: pairs of positions i < j < k with digits a then b.
        vector<array<array<long long, 10>, 10>> before(n);
        long long single[10] = {0};
        array<array<long long, 10>, 10> pair{};
        for (int k = 0; k < n; k++) {
            int d = s[k] - '0';
            before[k] = pair;
            for (int a = 0; a < 10; a++) pair[a][d] += single[a];
            single[d]++;
        }
        long long total = 0;
        long long singleRight[10] = {0};
        array<array<long long, 10>, 10> pairRight{};
        for (int k = n - 1; k >= 0; k--) {
            for (int a = 0; a < 10; a++)
                for (int b = 0; b < 10; b++)
                    total = (total + before[k][a][b] * pairRight[b][a]) % MOD;
            int d = s[k] - '0';
            for (int a = 0; a < 10; a++) pairRight[d][a] += singleRight[a];
            singleRight[d]++;
        }
        return (int)total;
    }
};
