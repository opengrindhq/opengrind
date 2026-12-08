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
        map<pair<int, int>, long long> pairCounts;
        for (auto& column : columns) {
            vector<int>& ys = column.second;
            sort(ys.begin(), ys.end());
            for (size_t i = 0; i < ys.size(); i++)
                for (size_t j = i + 1; j < ys.size(); j++)
                    pairCounts[make_pair(ys[i], ys[j])]++;
        }
        long long total = 0;
        for (auto& entry : pairCounts) total += entry.second * (entry.second - 1) / 2;
        return (int)total;
    }
};
