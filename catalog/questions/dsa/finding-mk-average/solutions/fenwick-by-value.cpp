#include <deque>
#include <vector>
using namespace std;

class MKAverage {
    static const int LIMIT = 100000;  // the largest value a number can take
    int m, k;
    deque<int> window;
    long long total = 0;
    vector<long long> counts;  // Fenwick tree: how many numbers in the window per range
    vector<long long> sums;    // Fenwick tree: the sum of those numbers

    void update(int value, long long change) {
        for (int i = value; i <= LIMIT; i += i & -i) {
            counts[i] += change;
            sums[i] += change * value;
        }
    }

    long long sumSmallest(long long c) {
        int pos = 0;
        long long count = 0, total = 0;
        for (int step = 1 << 16; step > 0; step >>= 1) {
            int nxt = pos + step;
            if (nxt <= LIMIT && count + counts[nxt] < c) {
                pos = nxt;
                count += counts[nxt];
                total += sums[nxt];
            }
        }
        return total + (c - count) * (pos + 1);
    }

public:
    MKAverage(int m, int k) : m(m), k(k), counts(LIMIT + 1, 0), sums(LIMIT + 1, 0) {}

    void addElement(int num) {
        window.push_back(num);
        total += num;
        update(num, 1);
        if ((int)window.size() > m) {
            int old = window.front();
            window.pop_front();
            total -= old;
            update(old, -1);
        }
    }

    int calculateMKAverage() {
        if ((int)window.size() < m) return -1;
        long long small = sumSmallest(k);
        long long large = total - sumSmallest(m - k);
        return (int)((total - small - large) / (m - 2 * k));
    }
};
