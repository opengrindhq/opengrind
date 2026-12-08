#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int largestInteger(int num) {
        string s = to_string(num);
        vector<int> evens, odds;
        for (char c : s) {
            int d = c - '0';
            if (d % 2 == 0) evens.push_back(d); else odds.push_back(d);
        }
        sort(evens.rbegin(), evens.rend());
        sort(odds.rbegin(), odds.rend());
        size_t ei = 0, oi = 0;
        int result = 0;
        for (char c : s) {
            int d = c - '0';
            int pick = d % 2 == 0 ? evens[ei++] : odds[oi++];
            result = result * 10 + pick;
        }
        return result;
    }
};
