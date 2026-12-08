#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<char>& original, vector<char>& changed,
                          vector<int>& cost) {
        const long long INF = 1LL << 60;
        // dist[a][b] is the cheapest way to turn letter a into letter b, through any chain of changes.
        vector<vector<long long>> dist(26, vector<long long>(26, INF));
        for (int i = 0; i < 26; i++) dist[i][i] = 0;
        for (size_t i = 0; i < original.size(); i++) {
            int a = original[i] - 'a', b = changed[i] - 'a';
            dist[a][b] = min(dist[a][b], (long long)cost[i]);
        }
        for (int k = 0; k < 26; k++)
            for (int i = 0; i < 26; i++)
                for (int j = 0; j < 26; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
        long long total = 0;
        for (size_t i = 0; i < source.size(); i++) {
            long long d = dist[source[i] - 'a'][target[i] - 'a'];
            if (d >= INF) return -1;
            total += d;
        }
        return total;
    }
};
