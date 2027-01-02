#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonSubpath(int n, vector<vector<int>>& paths) {
        const long long M1 = 67108859, M2 = 33554393, B1 = 131, B2 = 137;
        int k = (int)paths.size();
        int shortest = (int)paths[0].size();
        for (auto& p : paths) shortest = min(shortest, (int)p.size());
        vector<long long> pow1(shortest + 1, 1), pow2(shortest + 1, 1);
        for (int i = 1; i <= shortest; i++) {
            pow1[i] = pow1[i - 1] * B1 % M1;
            pow2[i] = pow2[i - 1] * B2 % M2;
        }
        vector<vector<long long>> h1(k), h2(k);
        for (int r = 0; r < k; r++) {
            h1[r].assign(paths[r].size() + 1, 0);
            h2[r].assign(paths[r].size() + 1, 0);
            for (size_t i = 0; i < paths[r].size(); i++) {
                h1[r][i + 1] = (h1[r][i] * B1 + paths[r][i] + 1) % M1;
                h2[r][i + 1] = (h2[r][i] * B2 + paths[r][i] + 1) % M2;
            }
        }
        int lo = 0, hi = shortest;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            set<long long> common;
            for (int r = 0; r < k; r++) {
                set<long long> keys;
                for (int s = 0; s + mid <= (int)paths[r].size(); s++) {
                    int end = s + mid;
                    long long a = ((h1[r][end] - h1[r][s] * pow1[mid]) % M1 + M1) % M1;
                    long long b = ((h2[r][end] - h2[r][s] * pow2[mid]) % M2 + M2) % M2;
                    long long key = a * M2 + b;
                    keys.insert(key);
                }
                if (r == 0) {
                    common = keys;
                } else {
                    set<long long> next;
                    for (long long x : common) {
                        if (keys.count(x)) next.insert(x);
                    }
                    common = next;
                }
                if (common.empty()) break;
            }
            if (!common.empty()) lo = mid; else hi = mid - 1;
        }
        return lo;
    }
};
