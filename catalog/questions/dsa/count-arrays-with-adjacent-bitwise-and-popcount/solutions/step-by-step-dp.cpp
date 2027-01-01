#include <vector>
using namespace std;

class Solution {
public:
    int countGreatArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        int size = m + 1;
        // Pascal's triangle: choose[a][b] is the number of ways to pick b of a places.
        vector<vector<long long>> choose(size, vector<long long>(size, 0));
        for (int a = 0; a < size; a++) {
            choose[a][0] = 1;
            for (int b = 1; b <= a; b++) choose[a][b] = choose[a - 1][b - 1] + choose[a - 1][b];
        }
        // partners[r][q]: how many values with q ones may sit next to one given value with r ones.
        vector<vector<long long>> partners(size, vector<long long>(size, 0));
        for (int r = 0; r < size; r++) {
            long long shared = choose[r][k];  // which k of its ones both values have
            int free = m - r;                 // the places where it has a 0
            for (int q = k; q < size; q++) partners[r][q] = shared * choose[free][q - k];
        }

        vector<long long> values = choose[m];  // how many values have r ones
        vector<long long> ways(size, 1);       // good arrays of this length that end at one given value with r ones
        for (int length = 2; length <= n; length++) {
            vector<long long> before = ways;
            for (int r = 0; r < size; r++) {
                long long total = 0;
                for (int q = 0; q < size; q++) total = (total + partners[r][q] * before[q]) % MOD;
                ways[r] = total;
            }
        }

        long long answer = 0;
        for (int r = 0; r < size; r++) answer = (answer + values[r] * ways[r]) % MOD;
        return (int)answer;
    }
};
