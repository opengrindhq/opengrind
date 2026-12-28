#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
    int size;
    // full[v] is the width of node v's span; cov[v] is how much of that span the union covers.
    vector<long long> full, cov;
    // cnt[v] counts the squares put on node v itself; each covers its whole span.
    vector<int> cnt;

    void redo(int v) {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    }

    // Add delta to the gaps lo .. hi-1, then redo every node whose covered width may have changed.
    void change(int lo, int hi, int delta) {
        int left = lo + size, right = hi + size;
        while (left < right) {
            if (left & 1) {
                cnt[left] += delta;
                redo(left);
                left++;
            }
            if (right & 1) {
                right--;
                cnt[right] += delta;
                redo(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (int v = (lo + size) >> 1; v >= 1; v >>= 1) redo(v);
        for (int v = (hi + size - 1) >> 1; v >= 1; v >>= 1) redo(v);
    }

public:
    double separateSquares(vector<vector<int>>& squares) {
        // Compress the x coordinates; the leaves of the tree are the gaps between neighbouring ones.
        vector<long long> xs;
        for (auto& s : squares) {
            xs.push_back(s[0]);
            xs.push_back((long long)s[0] + s[2]);
        }
        sort(xs.begin(), xs.end());
        xs.erase(unique(xs.begin(), xs.end()), xs.end());
        int leaves = (int)xs.size() - 1;
        size = 1;
        while (size < leaves) size <<= 1;
        full.assign(2 * size, 0);
        cov.assign(2 * size, 0);
        cnt.assign(2 * size, 0);
        for (int i = 0; i < leaves; i++) full[size + i] = xs[i + 1] - xs[i];
        for (int v = size - 1; v >= 1; v--) full[v] = full[2 * v] + full[2 * v + 1];

        // Each event is {height, +1 for a bottom edge or -1 for a top edge, first gap, gap after the last}.
        vector<array<long long, 4>> events;
        for (auto& s : squares) {
            int lo = lower_bound(xs.begin(), xs.end(), (long long)s[0]) - xs.begin();
            int hi = lower_bound(xs.begin(), xs.end(), (long long)s[0] + s[2]) - xs.begin();
            events.push_back({(long long)s[1], 1, lo, hi});
            events.push_back({(long long)s[1] + s[2], -1, lo, hi});
        }
        sort(events.begin(), events.end());

        // Sweep a line up through the edges. Between two edge heights the covered width stays the same.
        vector<array<long long, 3>> bands;  // {bottom, top, covered width}
        long long total = 0;
        size_t i = 0;
        while (i < events.size()) {
            long long bottom = events[i][0];
            while (i < events.size() && events[i][0] == bottom) {
                long long delta = events[i][1], lo = events[i][2], hi = events[i][3];
                change((int)lo, (int)hi, (int)delta);
                i++;
            }
            if (i < events.size()) {
                long long top = events[i][0];
                long long width = cov[1];
                total += width * (top - bottom);
                bands.push_back({bottom, top, width});
            }
        }

        // Climb the bands until half of the covered area is below, then solve inside that band.
        double half = total / 2.0;
        long long below = 0;
        for (auto& [low, high, covered] : bands) {
            long long gain = covered * (high - low);
            if (below + gain >= half) {
                return low + (half - below) / covered;
            }
            below += gain;
        }
        return (double)bands.back()[1];
    }
};
