#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int mostBooked(int n, vector<vector<int>>& meetings) {
        vector<vector<int>> byStart = meetings;
        sort(byStart.begin(), byStart.end());
        priority_queue<int, vector<int>, greater<int>> freeRooms;
        for (int r = 0; r < n; r++) freeRooms.push(r);
        // (finish time, room) for rooms in use, earliest finish first.
        // Waiting pushes finish times past 32 bits.
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> busy;
        vector<int> count(n, 0);
        for (auto& m : byStart) {
            int start = m[0], end = m[1];
            while (!busy.empty() && busy.top().first <= start) {
                freeRooms.push(busy.top().second);
                busy.pop();
            }
            int length = end - start;
            long long begins;
            int room;
            if (!freeRooms.empty()) {
                begins = start;
                room = freeRooms.top();
                freeRooms.pop();
            } else {
                // Every room is busy: the meeting begins when the first one finishes.
                begins = busy.top().first;
                room = busy.top().second;
                busy.pop();
            }
            long long finish = begins + length;
            busy.push({finish, room});
            count[room]++;
        }
        int best = 0;
        for (int r = 1; r < n; r++) {
            if (count[r] > count[best]) best = r;
        }
        return best;
    }
};
