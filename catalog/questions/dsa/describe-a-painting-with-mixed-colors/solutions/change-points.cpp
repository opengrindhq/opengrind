#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<long long>> splitPainting(vector<vector<int>>& segments) {
        // change[x]: how the sum of the colors covering the number line changes when it reaches position x.
        map<int, long long> change;
        for (auto& s : segments) {
            change[s[0]] += s[2];
            change[s[1]] -= s[2];
        }
        vector<pair<int, long long>> points(change.begin(), change.end());
        vector<vector<long long>> painting;
        long long total = 0;
        // The set of colors cannot change between two neighbouring change points, so each gap between them is one piece.
        for (size_t i = 0; i + 1 < points.size(); i++) {
            total += points[i].second;
            if (total > 0) painting.push_back({points[i].first, points[i + 1].first, total});
        }
        return painting;
    }
};
