#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int minTimeToType(string word) {
        int total = 0;
        int pos = 0;
        for (char ch : word) {
            int target = ch - 'a';
            int gap = abs(target - pos);
            int other = 26 - gap;
            int moves = min(gap, other);
            total += moves + 1;
            pos = target;
        }
        return total;
    }
};
