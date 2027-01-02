#include <utility>
#include <vector>
using namespace std;

class Solution {
    typedef pair<long long, long long> Point;

    vector<Point> upperHull(const vector<Point>& points) {
        vector<Point> hull;
        for (const Point& p : points) {
            while (hull.size() >= 2) {
                Point prev = hull[hull.size() - 2], last = hull.back();
                // Below 0: last is above the straight line from prev to p, so it stays.
                long long turn = (last.first - prev.first) * (p.second - prev.second)
                        - (last.second - prev.second) * (p.first - prev.first);
                if (turn < 0) break;
                hull.pop_back();
            }
            hull.push_back(p);
        }
        return hull;
    }

public:
    long long minTime(vector<int>& skill, vector<int>& mana) {
        int n = skill.size(), m = mana.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
        vector<Point> points;
        for (int i = 0; i < n; i++) points.push_back(make_pair(prefix[i], prefix[i + 1]));
        vector<Point> hull = upperHull(points);
        long long total = 0;
        for (int j = 0; j + 1 < m; j++) {
            long long a = mana[j], b = mana[j + 1];
            // Along the hull, a * y - b * x rises while a step gains more than it costs, then falls.
            int lo = 0, hi = (int)hull.size() - 1;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                long long gain = a * (hull[mid + 1].second - hull[mid].second);
                long long cost = b * (hull[mid + 1].first - hull[mid].first);
                if (gain <= cost) hi = mid;
                else lo = mid + 1;
            }
            long long gap = a * hull[lo].second - b * hull[lo].first;
            total += gap;
        }
        long long lastPotion = prefix[n] * mana[m - 1];
        return total + lastPotion;
    }
};
