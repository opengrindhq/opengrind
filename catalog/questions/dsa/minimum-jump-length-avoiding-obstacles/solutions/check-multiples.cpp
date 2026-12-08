#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minJumpLength(vector<int>& obstacles) {
        set<int> blocked(obstacles.begin(), obstacles.end());
        int top = *max_element(obstacles.begin(), obstacles.end());
        for (int jump = 1;; jump++) {
            bool hit = false;
            for (int spot = jump; spot <= top && !hit; spot += jump)
                hit = blocked.count(spot) > 0;
            if (!hit) return jump;
        }
    }
};
