#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long taskSchedulerII(vector<int>& tasks, int space) {
        // Day by day: a task waits while its type is still resting.
        long long day = 0;
        unordered_map<int, long long> readyOn;
        for (int task : tasks) {
            auto it = readyOn.find(task);
            long long ready = it == readyOn.end() ? 1 : it->second;
            long long today = day + 1;
            while (today < ready) {
                today += 1;
            }
            day = today;
            readyOn[task] = day + space + 1;
        }
        return day;
    }
};
