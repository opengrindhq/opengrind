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
        auto find = [&](int cell) {
            while (parent[cell] != cell) {
                parent[cell] = parent[parent[cell]];
                cell = parent[cell];
            }
            return cell;
        };
        vector<int> result(n);
        for (int day = 0; day < n; day++) {
            int first = lower_bound(coords.begin(), coords.end(), intervals[day][0]) - coords.begin();
            int last = lower_bound(coords.begin(), coords.end(), intervals[day][1]) - coords.begin();
            int total = 0;
            int k = find(first);
            while (k < last) {
                int gained = coords[k + 1] - coords[k];
                total += gained;
                int after = k + 1;
                parent[k] = after;
                k = find(after);
            }
            result[day] = total;
        }
        return result;
    }
};
