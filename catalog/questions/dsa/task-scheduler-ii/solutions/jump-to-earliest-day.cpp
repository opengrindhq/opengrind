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
            day += 1;
            auto it = lastDay.find(task);
            if (it != lastDay.end()) {
                day = max(day, it->second + space + 1);
            }
            lastDay[task] = day;
        }
        return day;
    }
};
