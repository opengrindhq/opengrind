#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double averageWaitingTime(vector<vector<int>>& customers) {
        long long freeAt = 0, total = 0;
        for (auto& c : customers) {
            long long start = max(freeAt, (long long)c[0]);
            freeAt = start + c[1];
            total += freeAt - c[0];
        }
        return (double)total / customers.size();
    }
};
