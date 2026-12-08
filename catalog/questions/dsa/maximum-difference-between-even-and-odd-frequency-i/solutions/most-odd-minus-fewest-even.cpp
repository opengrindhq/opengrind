#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(string s) {
        vector<int> count(26, 0);
        for (char ch : s) count[ch - 'a']++;
        int mostOdd = INT_MIN, fewestEven = INT_MAX;
        for (int c : count) {
            if (c == 0) continue;
            if (c % 2 == 1) mostOdd = max(mostOdd, c);
            else fewestEven = min(fewestEven, c);
        }
        return mostOdd - fewestEven;
    }
};
