#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int fillCups(vector<int>& amount) {
        int total = amount[0] + amount[1] + amount[2];
        int biggest = max(amount[0], max(amount[1], amount[2]));
        int half = (total + 1) / 2;
        int seconds = max(biggest, half);
        return seconds;
    }
};
