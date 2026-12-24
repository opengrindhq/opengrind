#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(int n, vector<vector<int>>& relations, vector<int>& time) {
        vector<int> finish(time);  // finish[i] is the earliest month course i + 1 can finish, as far as known so far
        bool changed = true;
        while (changed) {
            changed = false;
            for (auto& r : relations) {
                int before = r[0], course = r[1];
                int candidate = finish[before - 1] + time[course - 1];
                if (candidate > finish[course - 1]) {
                    finish[course - 1] = candidate;
                    changed = true;
                }
            }
        }
        return *max_element(finish.begin(), finish.end());
    }
};
