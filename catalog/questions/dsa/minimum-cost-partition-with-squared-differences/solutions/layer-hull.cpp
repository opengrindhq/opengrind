#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPartitionCost(vector<int>& positions, vector<int>& fees, int k) {
        int n = positions.size();
        const long long INF = LLONG_MAX / 4;
        vector<long long> prev(n + 1, INF);  // prev[i]: cheapest split of the first i indexes into the groups so far
        prev[0] = 0;
        long long best = INF;
        // A last group from s to a position x costs slopes[s] * x + icepts[s], plus x * x.
        vector<long long> slopes(n), icepts(n);
        for (int s = 0; s < n; s++) slopes[s] = -2LL * positions[s];

        // Line b is never the lowest when line c passes under line a no later than b does.
        auto useless = [&](int a, int b, int c) {
            return (icepts[c] - icepts[a]) * (slopes[a] - slopes[b]) <=
                   (icepts[b] - icepts[a]) * (slopes[a] - slopes[c]);
        };

        for (int g = 0; g < min(k, n); g++) {
            vector<long long> cur(n + 1, INF);
            vector<int> starts;  // starts still worth keeping, in the order they take the lead
            int head = 0;        // starts before head have been passed for good
            for (int i = 1; i <= n; i++) {
                int s = i - 1;
                if (prev[s] < INF) {
                    icepts[s] = prev[s] + fees[s] + 1LL * positions[s] * positions[s];
                    bool keep = true;
                    if ((int)starts.size() > head && slopes[starts.back()] == slopes[s]) {
                        // Equal positions give parallel lines: only the lower one matters.
                        if (icepts[starts.back()] <= icepts[s]) keep = false;
                        else starts.pop_back();
                    }
                    if (keep) {
                        while ((int)starts.size() - head >= 2 &&
                               useless(starts[starts.size() - 2], starts.back(), s)) {
                            starts.pop_back();
                        }
                        starts.push_back(s);
                    }
                }
                if ((int)starts.size() > head) {
                    long long x = positions[i - 1];
                    while ((int)starts.size() - head >= 2 &&
                           slopes[starts[head + 1]] * x + icepts[starts[head + 1]] <=
                               slopes[starts[head]] * x + icepts[starts[head]]) {
                        head++;
                    }
                    int start = starts[head];
                    cur[i] = slopes[start] * x + icepts[start] + x * x;
                }
            }
            prev = cur;
            best = min(best, prev[n]);
        }
        return (int)best;
    }
};
