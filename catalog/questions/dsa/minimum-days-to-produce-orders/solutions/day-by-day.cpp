#include <vector>
using namespace std;

class Solution {
public:
    long long minDays(vector<int>& times, long long orders) {
        // Try every day in turn, counting the items finished by then.
        long long day = 0;
        while (true) {
            day++;
            long long made = 0;
            for (int t : times) made += day / t;  // whole items this machine has finished
            if (made >= orders) return day;
        }
    }
};
