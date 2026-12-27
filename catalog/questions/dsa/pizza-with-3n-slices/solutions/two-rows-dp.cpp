#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSizeSlices(vector<int>& slices) {
        const long long NEG = -(1LL << 60);
        int picks = slices.size() / 3;
        int length = slices.size() - 1;  // each row leaves one slice out
        long long answer = 0;
        // The first and last slices touch, so you never get both. Solve the row that starts at slice 0
        // and leaves out the last slice, then the row that starts at slice 1 and leaves out the first.
        for (int first = 0; first <= 1; first++) {
            // best[i][j]: the most from the row's first i slices with j of them taken, no two of them touching.
            vector<vector<long long>> best(length + 1, vector<long long>(picks + 1, NEG));
            for (int i = 0; i <= length; i++) best[i][0] = 0;
            for (int i = 1; i <= length; i++) {
                int at = first + i - 1;
                int size = slices[at];
                for (int j = 1; j <= picks; j++) {
                    long long skip = best[i - 1][j];
                    long long before = best[max(i - 2, 0)][j - 1];
                    long long take = before + size;
                    best[i][j] = max(skip, take);
                }
            }
            answer = max(answer, best[length][picks]);
        }
        return (int)answer;
    }
};
