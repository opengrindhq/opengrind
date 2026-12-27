#include <deque>
#include <vector>
using namespace std;

class MKAverage {
    static const int LIMIT = 100000;  // the largest value a number can take
    int m, k;
    deque<int> window;
    long long total = 0;
    vector<long long> counts;  // Fenwick tree: how many of the window's numbers each block holds
    vector<long long> sums;    // Fenwick tree: what those numbers add up to

    void update(int value, long long change) {
        long long worth = change * value;
        for (int i = value; i <= LIMIT; i += i & -i) {
            counts[i] += change;
            sums[i] += worth;
        }
    }

    long long sumSmallest(long long c) {
        // Take every block that keeps the count below c. The next value fills the places left.
        int pos = 0;
        long long count = 0, taken = 0;
        for (int step = 1 << 16; step > 0; step >>= 1) {
            int nxt = pos + step;
            if (nxt <= LIMIT && count + counts[nxt] < c) {
                count += counts[nxt];
                taken += sums[nxt];
                pos = nxt;
            }
        }
        int value = pos + 1;
        long long rest = (c - count) * value;
        long long smallest = taken + rest;
        return smallest;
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
        long long middle = total - small - large;
        int kept = m - 2 * k;
        return (int)(middle / kept);
    }
};
