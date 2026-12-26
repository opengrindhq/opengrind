#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minDistinguishingColumns(vector<string>& strings) {
        int n = strings.size(), k = strings[0].size();
        // One bit for each pair of strings. A position's mask holds the pairs it tells apart.
        vector<unsigned long long> masks(k, 0ULL);
        unsigned long long everyone = 0ULL;
        int bit = 0;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++) {
                for (int c = 0; c < k; c++)
                    if (strings[i][c] != strings[j][c]) masks[c] |= 1ULL << bit;
                everyone |= 1ULL << bit;
                bit++;
            }
        vector<unsigned long long> columns;
        for (unsigned long long m : masks)
            if (m && find(columns.begin(), columns.end(), m) == columns.end()) columns.push_back(m);
        unordered_set<unsigned long long> seen{everyone};
        vector<unsigned long long> level{everyone};
        int steps = 0;
        while (true) {
            steps++;
            vector<unsigned long long> nxt;
            for (unsigned long long s : level)
                for (unsigned long long m : columns) {
                    // s: the pairs still tied. t: the ones left after checking this position too.
                    unsigned long long t = s & ~m;
                    if (t == 0ULL) return steps;
                    if (t != s && !seen.count(t)) {
                        seen.insert(t);
                        nxt.push_back(t);
                    }
                }
            level.swap(nxt);
        }
    }
};
