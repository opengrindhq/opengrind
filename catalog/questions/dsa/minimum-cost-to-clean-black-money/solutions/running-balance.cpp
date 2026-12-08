#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& houses) {
        long long total = 0, balance = 0;
        for (int h : houses) {
            balance += h;
            total += balance < 0 ? -balance : balance;
        }
        return total;
    }
};
