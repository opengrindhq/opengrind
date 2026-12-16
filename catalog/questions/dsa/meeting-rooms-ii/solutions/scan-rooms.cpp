#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRooms(vector<vector<int>>& intervals) {
        vector<vector<int>> meetings = intervals;
        sort(meetings.begin(), meetings.end());
        vector<int> roomEnds; // for each room, the time it is next free
        for (auto& meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            bool placed = false;
            for (int r = 0; r < (int)roomEnds.size(); r++) {
                int freeAt = roomEnds[r];
                if (freeAt <= start) {
                    roomEnds[r] = end;
                    placed = true;
                    break;
                }
            }
            if (!placed) {
                roomEnds.push_back(end); // every room is busy: open a new one
            }
        }
        return (int)roomEnds.size();
    }
};
