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
        set<pair<int, int>> fence;
        for (auto& p : chain(pts)) fence.insert(p);
        for (auto& p : chain(backwards)) fence.insert(p);
        vector<vector<int>> result;
        for (auto& p : fence) result.push_back({p.first, p.second});
        return result;
    }

private:
    long long cross(pair<int, int> o, pair<int, int> a, pair<int, int> b) {
        return (long long)(a.first - o.first) * (b.second - o.second)
             - (long long)(a.second - o.second) * (b.first - o.first);
    }

    vector<pair<int, int>> chain(const vector<pair<int, int>>& points) {
        vector<pair<int, int>> hull;
        for (auto& p : points) {
            // Only clockwise turns are popped, so trees on a straight side stay on the fence.
            while (hull.size() >= 2 && cross(hull[hull.size() - 2], hull.back(), p) < 0) hull.pop_back();
            hull.push_back(p);
        }
        return hull;
    }
};
