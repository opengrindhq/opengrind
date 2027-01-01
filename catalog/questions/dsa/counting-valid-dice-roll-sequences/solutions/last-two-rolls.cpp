#include <cstring>
#include <vector>
using namespace std;

class Solution {
public:
    int countRollSequences(int n) {
        const long long MOD = 1000000007LL;
        if (n == 1) return 6;
        auto coprime = [](int a, int b) {
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            return a == 1;
        };
        // allowed[x][y]: 1 when roll y may come right after roll x
        long long allowed[7][7];
        memset(allowed, 0, sizeof(allowed));
        for (int x = 1; x <= 6; x++)
            for (int y = 1; y <= 6; y++)
                if (x != y && coprime(x, y)) allowed[x][y] = 1;
        // pairs[x][y]: sequences whose last two rolls are x, then y
        long long pairs[7][7];
        memcpy(pairs, allowed, sizeof(pairs));
        for (int length = 3; length <= n; length++) {
            long long col[7];
            memset(col, 0, sizeof(col));
            for (int y = 1; y <= 6; y++)
                for (int x = 1; x <= 6; x++) col[y] = (col[y] + pairs[x][y]) % MOD;
            long long nxt[7][7];
            memset(nxt, 0, sizeof(nxt));
            for (int y = 1; y <= 6; y++)
                for (int w = 1; w <= 6; w++)
                    if (allowed[y][w]) nxt[y][w] = ((col[y] - pairs[w][y]) % MOD + MOD) % MOD;
            memcpy(pairs, nxt, sizeof(pairs));
        }
        long long total = 0;
        for (int x = 1; x <= 6; x++)
            for (int y = 1; y <= 6; y++) total = (total + pairs[x][y]) % MOD;
        return (int)total;
    }
};
