#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<char>& original, vector<char>& changed,
                          vector<int>& cost) {
        const long long INF = 1LL << 60;
        // dist[i][j] is the cheapest way known to turn letter i into letter j. A letter stays itself for free.
        vector<vector<long long>> dist(26, vector<long long>(26, INF));
        for (int i = 0; i < 26; i++) dist[i][i] = 0;
        for (size_t c = 0; c < original.size(); c++) {
            int a = original[c] - 'a', b = changed[c] - 'a';
            dist[a][b] = min(dist[a][b], (long long)cost[c]);
        }
        // Each letter k gets a turn as a stop: every pair i, j may now go i to k, then k to j.
        for (int k = 0; k < 26; k++)
            for (int i = 0; i < 26; i++)
                for (int j = 0; j < 26; j++) dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j]);
        long long total = 0;
        for (size_t p = 0; p < source.size(); p++) {
            int a = source[p] - 'a', b = target[p] - 'a';
            long long price = dist[a][b];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
};
