#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countRectangles(vector<vector<int>>& points) {
        map<int, vector<int>> columns;
        for (auto& p : points) columns[p[0]].push_back(p[1]);
        // How many columns have a point at both heights, for each pair (low, high).
        map<pair<int, int>, long long> pairCounts;
        for (auto& column : columns) {
            vector<int>& ys = column.second;
            sort(ys.begin(), ys.end());
            for (size_t i = 0; i < ys.size(); i++) {
                for (size_t j = i + 1; j < ys.size(); j++) {
                    int low = ys[i], high = ys[j];
                    pairCounts[{low, high}]++;
                }
            }
        }
        long long total = 0;
        for (auto& entry : pairCounts) {
            // Any two of the columns that share these heights make a rectangle.
            long long shared = entry.second;
            long long rectangles = shared * (shared - 1) / 2;
            total += rectangles;
        }
        return (int)total;
    }
};
