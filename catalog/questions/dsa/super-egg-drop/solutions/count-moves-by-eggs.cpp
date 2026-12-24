#include <vector>
using namespace std;

class Solution {
public:
    int superEggDrop(int k, int n) {
        // covered[j]: floors that j eggs can settle with the drops so far
        vector<int> covered(k + 1, 0);
        int moves = 0;
        while (covered[k] < n) {
            moves++;
            for (int j = k; j > 0; j--) {
                int below = covered[j - 1]; // the egg breaks: one egg and one drop fewer
                int above = covered[j];     // the egg survives: one drop fewer
                covered[j] = below + 1 + above;
            }
        }
        return moves;
    }
};
