#include <algorithm>
using namespace std;

class Solution {
public:
    int maxSegments(int n, int x, int y, int z) {
        return mostPieces(n, x, y, z);
    }

private:
    // Most pieces that use up exactly `rest`, or -1 if it can't be cut exactly.
    int mostPieces(int rest, int x, int y, int z) {
        if (rest == 0) {
            return 0;
        }
        int most = -1;
        for (int piece : {x, y, z}) {
            if (piece <= rest) {
                int left = rest - piece;
                int after = mostPieces(left, x, y, z);  // pieces in what is left
                if (after >= 0) {
                    int count = after + 1;
                    most = max(most, count);
                }
            }
        }
        return most;
    }
};
