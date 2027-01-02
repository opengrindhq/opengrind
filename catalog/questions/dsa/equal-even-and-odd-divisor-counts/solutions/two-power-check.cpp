#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> splitTeamsEqually(vector<int>& numbers) {
        vector<bool> result;
        for (int n : numbers) {
            int byTwo = n % 2;    // 0 when doubling the odd divisors gives divisors of n
            int byFour = n % 4;   // 0 when doubling them a second time does too
            result.push_back(byTwo == 0 && byFour != 0);
        }
        return result;
    }
};
