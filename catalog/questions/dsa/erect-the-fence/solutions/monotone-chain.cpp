#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> outerTrees(vector<vector<int>>& trees) {
        vector<pair<int, int>> pts;
        for (auto& t : trees) pts.push_back({t[0], t[1]});
        sort(pts.begin(), pts.end());
        vector<pair<int, int>> backwards(pts.rbegin(), pts.rend());

        vector<pair<int, int>> lower = chain(pts);
        vector<pair<int, int>> upper = chain(backwards);
        set<pair<int, int>> fence(lower.begin(), lower.end());
        fence.insert(upper.begin(), upper.end());

        vector<vector<int>> result;
        for (auto& p : fence) result.push_back({p.first, p.second});
        return result;
    }

private:
    int cross(pair<int, int> o, pair<int, int> a, pair<int, int> b) {
        return (a.first - o.first) * (b.second - o.second)
             - (a.second - o.second) * (b.first - o.first);
    }

    vector<pair<int, int>> chain(const vector<pair<int, int>>& points) {
        vector<pair<int, int>> hull;
        for (auto& p : points) {
            while (hull.size() >= 2) {
                pair<int, int> prev = hull[hull.size() - 2], last = hull.back();
                int turn = cross(prev, last, p);
                // Only a right (clockwise) turn removes a tree, so trees on a straight side stay.
                if (turn >= 0) break;
                hull.pop_back();
            }
            hull.push_back(p);
        }
        return hull;
    }
};
