#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTwoEvents(vector<vector<int>>& events) {
        vector<vector<int>> sorted = events;
        sort(sorted.begin(), sorted.end());
        int n = sorted.size();
        vector<int> starts(n);
        for (int i = 0; i < n; i++) starts[i] = sorted[i][0];

        // best[i] is the largest value among events i and later in the sorted list.
        vector<int> best(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) best[i] = max(best[i + 1], sorted[i][2]);

        int answer = best[0];
        for (int i = 0; i < n; i++) {
            // First event that starts strictly after this one ends.
            int nxt = upper_bound(starts.begin(), starts.end(), sorted[i][1]) - starts.begin();
            answer = max(answer, sorted[i][2] + best[nxt]);
        }
        return answer;
    }
};
