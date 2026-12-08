#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTotal(int days, int window, vector<long long>& costs) {
        deque<int> best;
        long long total = 0;
        for (int i = 0; i < (int)costs.size(); i++) {
            while (!best.empty() && costs[best.back()] <= costs[i]) best.pop_back();
            best.push_back(i);
            if (best.front() <= i - window) best.pop_front();
            if (i >= window - 1) total += costs[best.front()];
        }
        return total;
    }
};
