#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDifferingPositions(string s) {
        int counts[26] = {0};
        for (char ch : s) {
            counts[ch - 'a']++;
        }
        int top = *max_element(counts, counts + 26);
        int n = (int)s.size();
        int others = n - top;
        int forced = max(0, top - others);
        return n - forced;
    }
};
