#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxSpread(vector<int>& photos, int k) {
        vector<int> a = photos;
        sort(a.begin(), a.end());
        int n = a.size();
        const int INF = INT_MAX;
        // best[j]: the smallest error when the first j sorted photos are split. INF while they are too few for a group.
        vector<int> best(n + 1, INF);
        best[0] = 0;
        for (int i = k; i <= n; i++) {
            int newest = a[i - 1];  // the last photo of the last group
            int last = i - k;       // the latest start that leaves k photos in the last group
            for (int j = 0; j <= last; j++) {
                if (best[j] < INF) {
                    int spread = newest - a[j];        // the error of the last group, if it starts at photo j
                    int score = max(best[j], spread);  // the error of the whole split
                    best[i] = min(best[i], score);
                }
            }
        }
        return best[n];
    }
};
