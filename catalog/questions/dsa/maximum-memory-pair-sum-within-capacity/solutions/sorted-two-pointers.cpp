#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countBestSelections(vector<long long>& downloads, vector<long long>& games, long long capacity) {
        vector<long long> d = downloads, g = games;
        sort(d.begin(), d.end());
        sort(g.begin(), g.end());
        long long best = 0;
        for (long long x : d) if (x <= capacity) best = max(best, x);
        for (long long y : g) if (y <= capacity) best = max(best, y);
        int j = (int)g.size() - 1;
        for (long long x : d) {
            while (j >= 0 && x + g[j] > capacity) j--;
            if (j >= 0) best = max(best, x + g[j]);
        }
        unordered_map<long long, long long> counts;
        for (long long y : g) counts[y]++;
        long long count = 0;
        for (long long x : d) {
            auto it = counts.find(best - x);
            if (it != counts.end()) count += it->second;
            if (x == best) count++;
        }
        for (long long y : g) if (y == best) count++;
        return count;
    }
};
