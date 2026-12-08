#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minPartitions(string n) {
        char best = '0';
        for (char c : n) best = max(best, c);
        return best - '0';
    }
};
