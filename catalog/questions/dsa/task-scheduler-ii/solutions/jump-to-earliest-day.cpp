#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long taskSchedulerII(vector<int>& tasks, int space) {
        long long day = 0;
        unordered_map<int, long long> lastDay;
        for (int task : tasks) {
            long long nextDay = day + 1;
            long long ready = 1; // a new type has no rest to wait out
            auto it = lastDay.find(task);
            if (it != lastDay.end()) {
                long long last = it->second;
                ready = last + space + 1;
            }
            day = max(nextDay, ready);
            lastDay[task] = day;
        }
        return day;
    }
};
