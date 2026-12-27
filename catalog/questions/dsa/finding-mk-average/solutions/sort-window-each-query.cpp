#include <algorithm>
#include <deque>
#include <numeric>
#include <vector>
using namespace std;

class MKAverage {
    int m, k;
    deque<int> window;

public:
    MKAverage(int m, int k) : m(m), k(k) {}

    void addElement(int num) {
        window.push_back(num);
        if ((int)window.size() > m) window.pop_front();
    }

    int calculateMKAverage() {
        if ((int)window.size() < m) return -1;
        vector<int> ordered(window.begin(), window.end());
        sort(ordered.begin(), ordered.end());
        vector<int> kept(ordered.begin() + k, ordered.begin() + (m - k));
        long long middle = accumulate(kept.begin(), kept.end(), 0LL);
        return (int)(middle / (long long)kept.size());
    }
};
