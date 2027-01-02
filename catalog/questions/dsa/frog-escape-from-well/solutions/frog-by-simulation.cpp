using namespace std;

class Solution {
public:
    int frogJumps(int depth, int up, int down) {
        long long height = 0;
        int jumps = 0;
        while (true) {
            jumps++;
            long long top = height + up;
            if (top >= depth) return jumps;  // out: no slide after this jump
            height = top - down;
        }
    }
};
