#include <algorithm>
#include <cstdlib>
#include <numeric>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPointsInsideSquare(vector<vector<int>>& points, string s) {
        int n = points.size();
        // A square centred at the origin with half-side d holds a point when its larger absolute coordinate is at most d.
        vector<long long> dist(n);
        for (int i = 0; i < n; i++) {
            dist[i] = max(llabs((long long)points[i][0]), llabs((long long)points[i][1]));
        }
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return dist[a] < dist[b]; });
        bool taken[26] = {false};
        int count = 0;
        int i = 0;
        while (i < n) {
            // Points at the same distance enter the square together.
            int j = i;
            while (j < n && dist[order[j]] == dist[order[i]]) j++;
            bool seenInGroup[26] = {false};
            for (int t = i; t < j; t++) {
                int tag = s[order[t]] - 'a';
                if (taken[tag] || seenInGroup[tag]) return count;
                seenInGroup[tag] = true;
            }
            for (int t = i; t < j; t++) taken[s[order[t]] - 'a'] = true;
            count += j - i;
            i = j;
        }
        return count;
    }
};
