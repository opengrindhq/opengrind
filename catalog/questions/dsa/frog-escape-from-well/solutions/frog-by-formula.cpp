using namespace std;

class Solution {
public:
    int frogJumps(int depth, int up, int down) {
        if (depth <= up) return 1;
        long long step = up - down;  // what one jump and slide gain
        long long gap = depth - up;  // from here or higher, one jump gets out
        long long cycles = (gap + step - 1) / step;  // round up: a part of a cycle needs a whole one
        long long jumps = cycles + 1;
        return (int)jumps;
    }
};
