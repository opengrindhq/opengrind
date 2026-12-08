#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
    int size;
    vector<long long> full, cov;
    vector<int> cnt;

    void refresh(int v) {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    }

    // Add delta to the gaps lo .. hi-1, then refresh every node whose covered width may have changed.
    void change(int lo, int hi, int delta) {
        int left = lo + size, right = hi + size;
        int first = left, last = right;
        while (left < right) {
            if (left & 1) {
                cnt[left] += delta;
                refresh(left);
                left++;
            }
            if (right & 1) {
                right--;
                cnt[right] += delta;
                refresh(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (int v = first >> 1; v >= 1; v >>= 1) refresh(v);
        for (int v = (last - 1) >> 1; v >= 1; v >>= 1) refresh(v);
    }

public:
    double separateSquares(vector<vector<int>>& squares) {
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

        vector<array<long long, 4>> events;
        for (auto& s : squares) {
            int lo = lower_bound(xs.begin(), xs.end(), (long long)s[0]) - xs.begin();
            int hi = lower_bound(xs.begin(), xs.end(), (long long)s[0] + s[2]) - xs.begin();
            events.push_back({(long long)s[1], 1, lo, hi});
            events.push_back({(long long)s[1] + s[2], -1, lo, hi});
        }
        sort(events.begin(), events.end());

        // Each slab is (bottom, top, covered width); the width holds for the whole slab.
        vector<array<long long, 3>> slabs;
        size_t i = 0;
        while (i < events.size()) {
            long long y = events[i][0];
            while (i < events.size() && events[i][0] == y) {
                change((int)events[i][2], (int)events[i][3], (int)events[i][1]);
                i++;
            }
            if (i < events.size()) slabs.push_back({y, events[i][0], cov[1]});
        }
        long long total = 0;
        for (auto& s : slabs) total += s[2] * (s[1] - s[0]);
        long long below = 0;
        for (auto& s : slabs) {
            long long area = s[2] * (s[1] - s[0]);
            if (2 * (below + area) >= total) {
                return (double)s[0] + (double)(total - 2 * below) / (2.0 * (double)s[2]);
            }
            below += area;
        }
        return (double)slabs.back()[1];
    }
};
