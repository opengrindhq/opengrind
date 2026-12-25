#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<char>& original, vector<char>& changed,
                          vector<int>& cost) {
        const long long INF = 1LL << 60;
        // table[i][j] is the cheapest way to turn letter i into letter j, one row for each starting letter.
        vector<vector<long long>> table;
        for (int start = 0; start < 26; start++) {
            vector<long long> dist(26, INF);
            dist[start] = 0;
            // Go over every change until nothing gets cheaper. A cheapest chain has at most 25 changes.
            for (int round = 0; round < 26; round++) {
                bool moved = false;
                for (size_t c = 0; c < original.size(); c++) {
                    int a = original[c] - 'a', b = changed[c] - 'a';
                    if (dist[a] + cost[c] < dist[b]) {
                        dist[b] = dist[a] + cost[c];
                        moved = true;
                    }
                }
                if (!moved) break;
            }
            table.push_back(dist);
        }
        long long total = 0;
        for (size_t p = 0; p < source.size(); p++) {
            long long price = table[source[p] - 'a'][target[p] - 'a'];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
};
