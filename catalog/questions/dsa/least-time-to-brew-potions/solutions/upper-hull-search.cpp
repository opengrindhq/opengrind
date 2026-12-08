#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTime(vector<int>& skill, vector<int>& mana) {
        int n = skill.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
        vector<pair<long long, long long>> hull;
        for (int i = 0; i < n; i++) {
            long long x = prefix[i], y = prefix[i + 1];
            while (hull.size() >= 2) {
                pair<long long, long long> o = hull[hull.size() - 2];
                pair<long long, long long> a = hull.back();
                long long cross = (a.first - o.first) * (y - o.second) - (a.second - o.second) * (x - o.first);
                if (cross < 0) break;
                hull.pop_back();
            }
            hull.push_back(make_pair(x, y));
        }
        long long total = 0;
        int m = mana.size();
        for (int j = 0; j + 1 < m; j++) {
            long long a = mana[j], b = mana[j + 1];
            int lo = 0, hi = (int)hull.size() - 1;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                long long dx = hull[mid + 1].first - hull[mid].first;
                long long dy = hull[mid + 1].second - hull[mid].second;
                if (a * dy <= b * dx) hi = mid;
                else lo = mid + 1;
            }
            total += a * hull[lo].second - b * hull[lo].first;
        }
        return total + prefix[n] * mana[m - 1];
    }
};
