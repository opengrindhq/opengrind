#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestWay(string source, string target) {
        int m = target.size();
        int none = m + 1;  // more pieces than any real answer: no way found
        vector<int> rest(m + 1, none);  // rest[k]: the fewest pieces for target from k on
        rest[m] = 0;
        for (int start = m - 1; start >= 0; start--) {
            int end = start;
            for (char ch : source) {
                if (end < m && ch == target[end]) {
                    end++;
                    rest[start] = min(rest[start], 1 + rest[end]);
                }
            }
        }
        return rest[0] < none ? rest[0] : -1;
    }
};
