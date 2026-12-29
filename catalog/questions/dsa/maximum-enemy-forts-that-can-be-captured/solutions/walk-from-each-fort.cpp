#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int captureForts(vector<int>& forts) {
        int n = (int)forts.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            if (forts[i] != 1) {
                continue;
            }
            for (int step = -1; step <= 1; step += 2) {
                int j = i + step;
                while (j >= 0 && j < n && forts[j] == 0) {
                    j += step;
                }
                int low = min(i, j);
                int high = max(i, j);
                int passed = high - low - 1;
                int captured = 0;
                if (j >= 0 && j < n && forts[j] == -1) {
                    captured = passed;
                }
                best = max(best, captured);
            }
        }
        return best;
    }
};
