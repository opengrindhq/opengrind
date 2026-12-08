#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int videoStitching(vector<vector<int>>& clips, int time) {
        // furthest[p] is the furthest end among clips that start at point p.
        vector<int> furthest(time + 1, 0);
        for (auto& clip : clips) {
            if (clip[0] <= time) {
                furthest[clip[0]] = max(furthest[clip[0]], clip[1]);
            }
        }
        int count = 0, covered = 0, reach = 0;
        for (int point = 0; point < time; point++) {
            reach = max(reach, furthest[point]);
            if (point == covered) {
                // The cover has run out here: take the furthest clip that reaches past this point.
                if (reach <= point) {
                    return -1;
                }
                count++;
                covered = reach;
                if (covered >= time) {
                    break;
                }
            }
        }
        return covered >= time ? count : -1;
    }
};
