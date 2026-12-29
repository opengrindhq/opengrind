#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int closestTarget(vector<string>& words, string target, int startIndex) {
        int n = words.size();
        int best = -1;
        for (int step : {1, -1}) {
            for (int moves = 0; moves < n; moves++) {
                int at = (startIndex + step * moves + n) % n;
                if (words[at] == target) {
                    if (best == -1 || moves < best) {
                        best = moves;
                    }
                    break;
                }
            }
        }
        return best;
    }
};
