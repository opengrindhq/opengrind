#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDepth(string s) {
        int depth = 0, best = 0;
        for (char ch : s) {
            if (ch == '(') {
                depth++;
                best = max(best, depth);
            } else if (ch == ')') {
                depth--;
            }
        }
        return best;
    }
};
