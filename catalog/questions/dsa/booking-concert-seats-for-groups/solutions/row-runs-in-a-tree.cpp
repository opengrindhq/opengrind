#include <algorithm>
#include <vector>
using namespace std;

class ConcertHall {
    long long m;
    int size;
    int firstOpen;
    vector<long long> nextFree;  // each row's empty seats run from nextFree[r] to the last seat
    vector<long long> best;      // the longest empty run in one row, over a range of rows
    vector<long long> total;     // the empty seats over a range of rows

    void pull(int i) {
        best[i] = max(best[2 * i], best[2 * i + 1]);
        total[i] = total[2 * i] + total[2 * i + 1];
    }

    void setRow(int r) {
        int i = size + r;
        best[i] = total[i] = m - nextFree[r];
        for (i /= 2; i >= 1; i /= 2) pull(i);
    }

    // The smallest row in lo..hi, at most limit, with k empty seats in a run. Returns -1 if there is none.
    int firstFit(int node, int lo, int hi, long long k, int limit) {
        long long longest = best[node];
        if (lo > limit || longest < k) return -1;
        if (lo == hi) return lo;
        int mid = (lo + hi) / 2;
        int found = firstFit(2 * node, lo, mid, k, limit);
        if (found == -1) found = firstFit(2 * node + 1, mid + 1, hi, k, limit);
        return found;
    }

    // The empty seats in rows 0 to limit.
    long long emptyUpTo(int limit) {
        int lo = size, hi = size + limit + 1;
        long long sum = 0;
        while (lo < hi) {
            if (lo & 1) sum += total[lo++];
            if (hi & 1) sum += total[--hi];
            lo >>= 1;
            hi >>= 1;
        }
        return sum;
    }

public:
    ConcertHall(int n, int m) : m(m), size(1), firstOpen(0), nextFree(n, 0) {
        while (size < n) size *= 2;
        best.assign(2 * size, 0);
        total.assign(2 * size, 0);
        for (int r = 0; r < n; r++) best[size + r] = total[size + r] = m;
        for (int i = size - 1; i >= 1; i--) pull(i);
    }

    vector<int> gather(int k, int maxRow) {
        int r = firstFit(1, 0, size - 1, k, maxRow);
        if (r == -1) return {};
        int seat = (int)nextFree[r];
        nextFree[r] += k;
        setRow(r);
        return {r, seat};
    }

    bool scatter(int k, int maxRow) {
        if (emptyUpTo(maxRow) < k) return false;
        long long need = k;
        while (need > 0) {
            while (nextFree[firstOpen] == m) firstOpen++;
            long long take = min(need, m - nextFree[firstOpen]);
            nextFree[firstOpen] += take;
            need -= take;
            setRow(firstOpen);
        }
        return true;
    }
};
