#include <vector>
using namespace std;

class RateLimiter {
    int maxCalls, window;
    vector<int> times;
    int head = 0;
public:
    RateLimiter(int maxCalls, int window) : maxCalls(maxCalls), window(window) {}
    bool allow(int time) {
        int cutoff = time - window;
        while (head < (int)times.size() && times[head] <= cutoff) head++;
        int inWindow = (int)times.size() - head;
        if (inWindow < maxCalls) {
            times.push_back(time);
            return true;
        }
        return false;
    }
};
