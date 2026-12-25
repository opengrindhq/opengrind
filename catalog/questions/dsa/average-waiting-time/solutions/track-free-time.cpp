#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double averageWaitingTime(vector<vector<int>>& customers) {
        long long freeAt = 0, total = 0;
        for (auto& customer : customers) {
            long long arrival = customer[0], cookTime = customer[1];
            long long start = max(freeAt, arrival);
            freeAt = start + cookTime;
            long long wait = freeAt - arrival;
            total += wait;
        }
        return (double)total / customers.size();
    }
};
