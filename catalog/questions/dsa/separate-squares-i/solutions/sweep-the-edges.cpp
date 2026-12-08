#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double separateSquares(vector<vector<int>>& squares) {
        map<long long, long long> widthChange;
        long long total = 0;
        for (auto& s : squares) {
            long long y = s[1], side = s[2];
            total += side * side;
            widthChange[y] += side;
            widthChange[y + side] -= side;
        }
        vector<pair<long long, long long>> edges(widthChange.begin(), widthChange.end());
        long long width = 0, below = 0;
        for (size_t i = 0; i + 1 < edges.size(); i++) {
            width += edges[i].second;
            long long gain = width * (edges[i + 1].first - edges[i].first);
            if (2 * (below + gain) >= total)
                return edges[i].first + (double)(total - 2 * below) / (2.0 * width);
            below += gain;
        }
        return (double)edges.back().first;
    }
};
