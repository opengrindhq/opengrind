#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixRank(vector<vector<int>>& matrix) {
        return max(rankMod(matrix, 1000000007LL), rankMod(matrix, 998244353LL));
    }

private:
    static long long modPow(long long b, long long e, long long m) {
        long long result = 1;
        b %= m;
        while (e > 0) {
            if (e & 1) result = result * b % m;
            b = b * b % m;
            e >>= 1;
        }
        return result;
    }

    static int rankMod(const vector<vector<int>>& matrix, long long P) {
        int n = matrix.size(), m = matrix[0].size();
        vector<vector<long long>> a(n, vector<long long>(m));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                a[i][j] = ((matrix[i][j] % P) + P) % P;
        int rank = 0;
        for (int col = 0; col < m && rank < n; col++) {
            int pivot = -1;
            for (int r = rank; r < n; r++)
                if (a[r][col] != 0) { pivot = r; break; }
            if (pivot < 0) continue;
            swap(a[rank], a[pivot]);
            long long inv = modPow(a[rank][col], P - 2, P);
            for (int r = rank + 1; r < n; r++) {
                if (a[r][col] == 0) continue;
                long long f = a[r][col] * inv % P;
                for (int c = col; c < m; c++)
                    a[r][c] = ((a[r][c] - f * a[rank][c]) % P + P) % P;
            }
            rank++;
        }
        return rank;
    }
};
