#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxA(int n) {
        vector<int> best(n + 1, 0);  // best[p]: the most A's after p presses
        for (int presses = 1; presses <= n; presses++) {
            best[presses] = best[presses - 1] + 1;  // one more A
            for (int start = 1; start <= presses - 3; start++) {
                int kept = best[start];
                int copies = presses - start - 1;  // the text already there, plus one for each paste
                int made = kept * copies;
                best[presses] = max(best[presses], made);
            }
        }
        return best[n];
    }
};
