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
        return n - max(0, 2 * top - n);
    }
};
