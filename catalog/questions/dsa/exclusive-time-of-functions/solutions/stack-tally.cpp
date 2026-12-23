#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> exclusiveTime(int n, vector<string>& logs) {
        vector<long long> times(n, 0);
        vector<int> running;
        long long free = 0;  // the first time not yet charged to any call
        for (const string& log : logs) {
            size_t first = log.find(':');
            size_t second = log.find(':', first + 1);
            int fid = stoi(log.substr(0, first));
            long long t = stoll(log.substr(second + 1));
            bool isStart = log.compare(first + 1, 5, "start") == 0;
            if (isStart) {
                if (!running.empty()) {
                    int owner = running.back();
                    long long charged = t - free;
                    times[owner] += charged;
                }
                running.push_back(fid);
                free = t;
            } else {
                int owner = running.back();
                running.pop_back();
                long long charged = t - free + 1;
                times[owner] += charged;
                free = t + 1;
            }
        }
        return vector<int>(times.begin(), times.end());
    }
};
