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
        // paths[r][q]: ways to go from one given value with r ones to any value with q ones, `jump` places away.
        // For a jump of 1 these are its partners: share k ones, and put the other q - k where it has a 0.
        vector<vector<long long>> paths(size, vector<long long>(size, 0));
        for (int r = 0; r < size; r++)
            for (int q = k; q < size; q++)
                paths[r][q] = choose[r][k] * choose[m - r][q - k] % MOD;
        vector<long long> values = choose[m];  // how many values have r ones

        auto matMul = [&](const vector<vector<long long>>& a, const vector<vector<long long>>& b) {
            vector<vector<long long>> res(size, vector<long long>(size, 0));
            for (int i = 0; i < size; i++)
                for (int mid = 0; mid < size; mid++)
                    for (int j = 0; j < size; j++)
                        res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
            return res;
        };
        auto matVec = [&](const vector<vector<long long>>& a, const vector<long long>& v) {
            vector<long long> out(size, 0);
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    out[i] = (out[i] + a[i][j] * v[j]) % MOD;
            return out;
        };

        vector<long long> ways(size, 1);  // good arrays of this length that end at one given value with r ones
        int length = 1;
        int jump = 1;
        while (length < n) {
            int left = n - length;
            if (left & jump) {  // this jump is one of the powers of two that add up to n - 1
                ways = matVec(paths, ways);
                length += jump;
            }
            paths = matMul(paths, paths);
            jump *= 2;
        }

        long long answer = 0;
        for (int r = 0; r < size; r++) answer = (answer + values[r] * ways[r]) % MOD;
        return (int)answer;
    }
};
