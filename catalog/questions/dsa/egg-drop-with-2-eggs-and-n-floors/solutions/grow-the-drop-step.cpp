using namespace std;

class Solution {
public:
    int twoEggDrop(int n) {
        int moves = 0;
        long long covered = 0;  // floors the planned drops can settle so far
        while (covered < n) {
            moves++;
            // The next drop in the plan covers one floor more than the drop after it.
            covered += moves;
        }
        return moves;
    }
};
