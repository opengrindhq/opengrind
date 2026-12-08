#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> paintNewArea(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<int> coords;
        for (auto& iv : intervals) {
            coords.push_back(iv[0]);
            coords.push_back(iv[1]);
        }
        sort(coords.begin(), coords.end());
        coords.erase(unique(coords.begin(), coords.end()), coords.end());
        int m = coords.size();
        vector<int> parent(m);
        for (int i = 0; i < m; i++) parent[i] = i;
        auto findRoot = [&](int k) {
            while (parent[k] != k) {
                parent[k] = parent[parent[k]];
                k = parent[k];
            }
            return k;
        };
        vector<int> result(n);
        for (int day = 0; day < n; day++) {
            int start = lower_bound(coords.begin(), coords.end(), intervals[day][0]) - coords.begin();
            int end = lower_bound(coords.begin(), coords.end(), intervals[day][1]) - coords.begin();
            int total = 0;
            int k = findRoot(start);
            while (k < end) {
                total += coords[k + 1] - coords[k];
                parent[k] = k + 1;
                k = findRoot(k + 1);
            }
            result[day] = total;
        }
        return result;
    }
};
