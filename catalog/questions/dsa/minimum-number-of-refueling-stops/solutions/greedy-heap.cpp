#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minRefuelStops(int target, int startFuel, vector<vector<int>>& stations) {
        priority_queue<int> passed;  // fuel of the stations passed and not used yet, biggest first
        long long reach = startFuel;
        int stops = 0;
        vector<vector<int>> all = stations;
        all.push_back({target, 0});
        for (const vector<int>& place : all) {
            int pos = place[0], amount = place[1];
            while (reach < pos) {
                if (passed.empty()) return -1;
                int biggest = passed.top();
                passed.pop();
                reach += biggest;
                stops++;
            }
            passed.push(amount);
        }
        return stops;
    }
};
