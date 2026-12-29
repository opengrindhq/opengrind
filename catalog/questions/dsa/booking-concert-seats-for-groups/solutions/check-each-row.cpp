#include <algorithm>
#include <vector>
using namespace std;

class ConcertHall {
    long long m;
    vector<long long> nextFree;  // each row's empty seats run from nextFree[r] to the last seat

public:
    ConcertHall(int n, int m) : m(m), nextFree(n, 0) {}

    vector<int> gather(int k, int maxRow) {
        for (int r = 0; r <= maxRow; r++) {
            int seat = (int)nextFree[r];
            if (m - seat >= k) {
                nextFree[r] += k;
                return {r, seat};
            }
        }
        return {};
    }

    bool scatter(int k, int maxRow) {
        long long empty = 0;
        for (int r = 0; r <= maxRow; r++) empty += m - nextFree[r];
        if (empty < k) return false;
        long long need = k;
        for (int r = 0; need > 0; r++) {
            long long take = min(need, m - nextFree[r]);
            nextFree[r] += take;
            need -= take;
        }
        return true;
    }
};
