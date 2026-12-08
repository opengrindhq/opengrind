#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int fillCups(vector<int>& amount) {
        int total = amount[0] + amount[1] + amount[2];
        int biggest = max(amount[0], max(amount[1], amount[2]));
        return max(biggest, (total + 1) / 2);
    }
};
