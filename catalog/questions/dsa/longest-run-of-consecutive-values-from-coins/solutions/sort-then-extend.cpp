#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaximumConsecutive(vector<int>& coins) {
        vector<int> ordered(coins);
        sort(ordered.begin(), ordered.end());
        long long reach = 1;  // every amount below reach is makeable
        for (int c : ordered) {
            if (c > reach) break;
            reach += c;
        }
        return (int)reach;
    }
};
