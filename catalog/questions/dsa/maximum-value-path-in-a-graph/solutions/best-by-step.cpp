#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxValuePath(vector<int>& values, vector<vector<int>>& edges, int k) {
        int n = values.size();
        const long long NONE = LLONG_MIN;
        vector<vector<int>> incoming(n);
        for (auto& e : edges) incoming[e[1]].push_back(e[0]);
        vector<long long> bestEnd(values.begin(), values.end());
        long long answer = *max_element(values.begin(), values.end());
        for (int step = 0; step < k; step++) {
            vector<long long> nextEnd(n, NONE);
            for (int v = 0; v < n; v++) {
                long long bestIn = NONE;
                for (int u : incoming[v])
                    if (bestEnd[u] != NONE) bestIn = max(bestIn, bestEnd[u]);
                if (bestIn != NONE) {
                    nextEnd[v] = values[v] + bestIn;
                    answer = max(answer, nextEnd[v]);
                }
            }
            bestEnd = nextEnd;
        }
        return answer;
    }
};
