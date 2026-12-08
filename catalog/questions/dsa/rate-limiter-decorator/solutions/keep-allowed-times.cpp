#include <vector>
using namespace std;

class RateLimiter {
    int maxCalls, window;
    vector<int> times;
    size_t head = 0;
public:
    RateLimiter(int maxCalls, int window) : maxCalls(maxCalls), window(window) {}
    bool allow(int time) {
        while (head < times.size() && times[head] <= time - window) head++;
        if (times.size() - head < (size_t)maxCalls) {
            times.push_back(time);
            return true;
        }
        return false;
    }
};
