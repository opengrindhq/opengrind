#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int mostBooked(int n, vector<vector<int>>& meetings) {
        vector<vector<int>> sorted_meetings = meetings;
        sort(sorted_meetings.begin(), sorted_meetings.end());
        priority_queue<int, vector<int>, greater<int>> freeRooms;
        for (int r = 0; r < n; r++) freeRooms.push(r);
        // (finish time, room) for rooms in use, earliest finish first.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> busy;
        vector<int> count(n, 0);
        for (auto& m : sorted_meetings) {
            int start = m[0], end = m[1];
            while (!busy.empty() && busy.top().first <= start) {
                freeRooms.push(busy.top().second);
                busy.pop();
            }
            int room;
            if (!freeRooms.empty()) {
                room = freeRooms.top();
                freeRooms.pop();
                busy.push({end, room});
            } else {
                auto top = busy.top();
                busy.pop();
                room = top.second;
                busy.push({top.first + end - start, room});
            }
            count[room]++;
        }
        int best = 0;
        for (int r = 1; r < n; r++) {
            if (count[r] > count[best]) best = r;
        }
        return best;
    }
};
