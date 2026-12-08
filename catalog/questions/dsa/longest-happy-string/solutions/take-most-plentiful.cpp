#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string longestDiverseString(int a, int b, int c) {
        int counts[3] = {a, b, c};
        const char letters[3] = {'a', 'b', 'c'};
        string out;
        while (true) {
            int order[3] = {0, 1, 2};
            sort(order, order + 3, [&](int x, int y) { return counts[x] > counts[y]; });
            bool placed = false;
            for (int k = 0; k < 3; k++) {
                int i = order[k];
                if (counts[i] == 0) continue;
                int n = out.size();
                if (n >= 2 && out[n - 1] == letters[i] && out[n - 2] == letters[i]) continue;
                out.push_back(letters[i]);
                counts[i]--;
                placed = true;
                break;
            }
            if (!placed) break;
        }
        return out;
    }
};
