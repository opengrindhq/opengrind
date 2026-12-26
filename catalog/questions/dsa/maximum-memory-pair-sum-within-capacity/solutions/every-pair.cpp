#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countBestSelections(vector<long long>& downloads, vector<long long>& games, long long capacity) {
        // Brute force: try every item alone, then every download with every game.
        long long best = 0;
        for (long long x : downloads) if (x <= capacity) best = max(best, x);
        for (long long y : games) if (y <= capacity) best = max(best, y);
        for (long long x : downloads) {
            for (long long y : games) {
                long long total = x + y;
                if (total <= capacity) best = max(best, total);
            }
        }
        long long count = 0;
        for (long long x : downloads) if (x == best) count++;
        for (long long y : games) if (y == best) count++;
        for (long long x : downloads) {
            for (long long y : games) {
                if (x + y == best) count++;
            }
        }
        return count;
    }
};
