#include <deque>
using namespace std;

class MovingAverage {
    int size;
    // The last `size` values, oldest first, and their total.
    deque<int> window;
    long long total = 0;

public:
    MovingAverage(int size) : size(size) {}

    double next(int val) {
        window.push_back(val);
        total += val;
        if ((int)window.size() > size) {
            total -= window.front();
            window.pop_front();
        }
        int held = window.size();
        return (double)total / held;
    }
};
