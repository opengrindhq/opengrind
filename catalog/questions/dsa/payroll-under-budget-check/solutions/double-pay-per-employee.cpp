#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool underBudget(vector<int>& hours, long long budget, int hourlyRate) {
        long long doubledPay = 0;
        for (int worked : hours) {
            long long regular = min(worked, 40);
            long long overtime = max(worked - 40, 0);
            doubledPay += hourlyRate * (2 * regular + 3 * overtime);
        }
        return doubledPay < 2 * budget;
    }
};
