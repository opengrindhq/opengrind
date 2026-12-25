#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minPartitions(string n) {
        int best = 0;
        for (char c : n) {
            int digit = c - '0';
            best = max(best, digit);
        }
        return best;
    }
};
