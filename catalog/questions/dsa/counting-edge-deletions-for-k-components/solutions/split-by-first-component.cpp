#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countEdgeDeletions(int n, int k, int m) {
        long long mod = m;
        vector<vector<long long>> binom(n + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i <= n; i++) {
            binom[i][0] = 1 % mod;
            for (int j = 1; j <= i; j++) {
                binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
            }
        }
        // graphs[size]: all graphs on size vertices, connected or not
        vector<long long> graphs(n + 1);
        for (int size = 0; size <= n; size++) {
            graphs[size] = powMod(2, (long long)size * (size - 1) / 2, mod);
        }
        vector<long long> conn = connectedCounts(n, mod, binom, graphs);
        // ways[size][pieces]: graphs on size vertices in exactly that many pieces
        vector<vector<long long>> ways(n + 1, vector<long long>(k + 1, 0));
        ways[0][0] = 1 % mod;
        for (int size = 1; size <= n; size++) {
            for (int pieces = 1; pieces <= min(k, size); pieces++) {
                // splits[piece]: graphs where vertex 1's piece has that many vertices
                vector<long long> splits(size + 1, 0);
                for (int piece = 1; piece <= size; piece++) {
                    int others = size - piece;
                    long long choose = binom[size - 1][piece - 1];
                    splits[piece] = choose * conn[piece] % mod * ways[others][pieces - 1] % mod;
                }
                long long total = 0;
                for (long long split : splits) total += split;
                ways[size][pieces] = total % mod;
            }
        }
        long long answer = ways[n][k];
        if (k == 1) {
            answer = (answer - 1 + mod) % mod;
        }
        return (int)answer;
    }

private:
    static vector<long long> connectedCounts(int n, long long mod, const vector<vector<long long>>& binom,
                                             const vector<long long>& graphs) {
        // conn[size]: connected graphs on size vertices
        vector<long long> conn(n + 1, 0);
        for (int size = 1; size <= n; size++) {
            long long left = graphs[size];
            // take away the graphs where vertex 1's piece misses someone
            for (int piece = 1; piece < size; piece++) {
                int others = size - piece;
                long long choose = binom[size - 1][piece - 1];
                long long split = choose * conn[piece] % mod * graphs[others] % mod;
                left = (left - split + mod) % mod;
            }
            conn[size] = left;
        }
        return conn;
    }

    static long long powMod(long long base, long long exp, long long mod) {
        long long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
