#include <algorithm>
#include <climits>
#include <iterator>
#include <utility>
#include <vector>
using namespace std;

typedef pair<long long, long long> Pt;

class Solution {
public:
    long long closestPair(vector<vector<int>>& points) {
        vector<Pt> pts;
        for (auto& p : points) pts.push_back(Pt(p[0], p[1]));
        sort(pts.begin(), pts.end());
        return solve(pts, 0, (int)pts.size()).first;
    }

private:
    static long long dist(const Pt& a, const Pt& b) {
        long long dx = a.first - b.first, dy = a.second - b.second;
        return dx * dx + dy * dy;
    }

    static bool byY(const Pt& a, const Pt& b) { return a.second < b.second; }

    static pair<long long, vector<Pt>> solve(const vector<Pt>& pts, int lo, int hi) {
        if (hi - lo <= 3) {
            long long best = LLONG_MAX;
            for (int i = lo; i < hi; i++)
                for (int j = i + 1; j < hi; j++)
                    best = min(best, dist(pts[i], pts[j]));
            vector<Pt> out(pts.begin() + lo, pts.begin() + hi);
            sort(out.begin(), out.end(), byY);
            return make_pair(best, out);
        }
        int mid = (lo + hi) / 2;
        long long midX = pts[mid].first;
        auto left = solve(pts, lo, mid);
        auto right = solve(pts, mid, hi);
        long long best = min(left.first, right.first);
        vector<Pt> merged;
        merged.reserve(hi - lo);
        merge(left.second.begin(), left.second.end(), right.second.begin(), right.second.end(),
              back_inserter(merged), byY);
        vector<Pt> strip;
        for (const Pt& p : merged) {
            long long dx = p.first - midX;
            if (dx * dx < best) strip.push_back(p);
        }
        for (size_t i = 0; i < strip.size(); i++)
            for (size_t j = i + 1; j < strip.size(); j++) {
                long long dy = strip[j].second - strip[i].second;
                long long gap = dy * dy;
                if (gap >= best) break;
                long long d = dist(strip[i], strip[j]);
                best = min(best, d);
            }
        return make_pair(best, merged);
    }
};
