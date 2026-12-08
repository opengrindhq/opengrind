#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minRefuelStops(int target, int startFuel, vector<vector<int>>& stations) {
        priority_queue<long long> passed;  // fuel of the stations passed and not taken yet, biggest first
        long long reach = startFuel;
        int stops = 0;
        vector<vector<int>> all = stations;
        all.push_back({target, 0});
        for (const vector<int>& s : all) {
            while (reach < s[0]) {
                if (passed.empty()) return -1;
                reach += passed.top();
                passed.pop();
                stops++;
            }
            passed.push(s[1]);
        }
        return stops;
    }
};
