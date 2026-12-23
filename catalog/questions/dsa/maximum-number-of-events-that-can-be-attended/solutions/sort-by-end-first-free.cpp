#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEvents(vector<vector<int>>& events) {
        vector<vector<int>> byEnd = events;
        sort(byEnd.begin(), byEnd.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        unordered_map<int, int> nextFree;  // a taken day points to the day to try next
        auto firstFree = [&](int day) {
            int root = day;
            while (nextFree.count(root)) root = nextFree[root];
            while (day != root) {
                int up = nextFree[day];
                nextFree[day] = root;
                day = up;
            }
            return root;
        };
        int attended = 0;
        for (const auto& event : byEnd) {
            int start = event[0], end = event[1];
            int day = firstFree(start);
            if (day <= end) {
                nextFree[day] = day + 1;
                attended++;
            }
        }
        return attended;
    }
};
