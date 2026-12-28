#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTotal(int days, int window, vector<long long>& costs) {
        deque<int> best;  // positions still worth waiting for, costs falling from front to back
        long long total = 0;
        for (int i = 0; i < (int)costs.size(); i++) {
            int start = i - window + 1;  // a day's range is start..i; below 0, the first range isn't full yet
            while (!best.empty() && costs[best.back()] <= costs[i]) best.pop_back();  // beaten
            best.push_back(i);
            if (best.front() < start) best.pop_front();  // out of range
            if (start >= 0) {
                int pick = best.front();  // the front is the costliest in range
                total += costs[pick];
            }
        }
        return total;
    }
};
