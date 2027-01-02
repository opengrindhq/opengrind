#include <vector>
using namespace std;

class Solution {
public:
    bool canFirstPlayerWin(vector<int>& room1, vector<int>& room2) {
        long long total1 = 0, total2 = 0; // totals can pass the 32-bit limit
        for (int size : room1) total1 += size;
        for (int size : room2) total2 += size;
        return total1 != total2;
    }
};
