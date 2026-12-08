#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(string s) {
        int n = (int)s.size();
        vector<int> fromLeft(n + 1, 0), fromRight(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            int car = s[i - 1] == '1' ? 2 : 0;
            fromLeft[i] = min(i, fromLeft[i - 1] + car);
        }
        for (int j = 1; j <= n; j++) {
            int car = s[n - j] == '1' ? 2 : 0;
            fromRight[j] = min(j, fromRight[j - 1] + car);
        }
        int best = fromRight[n];
        for (int i = 0; i <= n; i++) {
            best = min(best, fromLeft[i] + fromRight[n - i]);
        }
        return best;
    }
};
