#include <string>
using namespace std;

class Solution {
public:
    int countCommandUnits(string s) {
        int total = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int width = end - start + 1;
                if (width == 1) {
                    total++;
                } else if (width == 2) {
                    int pair = (s[start] - '0') * 10 + (s[end] - '0');
                    if (pair <= 26) total++;
                }
            }
        }
        return total;
    }
};
