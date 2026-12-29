#include <vector>
using namespace std;

class Solution {
public:
    int minJumpLength(vector<int>& obstacles) {
        int jump = 1;
        while (true) {
            bool hit = false;
            for (int i = 0; i < (int)obstacles.size(); i++) {
                int remainder = obstacles[i] % jump;
                if (remainder == 0) {
                    hit = true;
                    break;
                }
            }
            if (!hit) return jump;
            jump++;
        }
    }
};
