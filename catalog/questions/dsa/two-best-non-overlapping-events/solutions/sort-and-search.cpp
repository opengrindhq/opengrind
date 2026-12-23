#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTwoEvents(vector<vector<int>>& events) {
        vector<vector<int>> byStart = events;
        sort(byStart.begin(), byStart.end());
        int n = byStart.size();
        vector<int> starts(n);
        for (int i = 0; i < n; i++) starts[i] = byStart[i][0];

        // best[i] is the largest value among events i and later in the sorted list.
        vector<int> best(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            int value = byStart[i][2];
            int later = best[i + 1];
            best[i] = max(value, later);
        }

        int answer = best[0];
        for (int i = 0; i < n; i++) {
            int end = byStart[i][1], value = byStart[i][2];
            // First event that starts strictly after this one ends.
            int nxt = upper_bound(starts.begin(), starts.end(), end) - starts.begin();
            int later = best[nxt];
            int total = value + later;
            answer = max(answer, total);
        }
        return answer;
    }
};
