#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minJumpLength(vector<int>& obstacles) {
        unordered_set<int> blocked(obstacles.begin(), obstacles.end());
        int top = *max_element(obstacles.begin(), obstacles.end());
        int jump = 1;
        while (true) {
            int spot = jump;
            while (spot <= top && !blocked.count(spot)) spot += jump;
            if (spot > top) return jump;
            jump++;
        }
    }
};
