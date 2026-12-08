#include <vector>
using namespace std;

class Solution {
public:
    bool canFirstPlayerWin(vector<int>& room1, vector<int>& room2) {
        long long a = 0, b = 0;
        for (int x : room1) a += x;
        for (int x : room2) b += x;
        return a != b;
    }
};
