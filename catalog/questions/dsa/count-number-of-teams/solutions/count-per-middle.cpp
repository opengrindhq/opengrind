#include <vector>
using namespace std;

class Solution {
public:
    int numTeams(vector<int>& rating) {
        int n = rating.size();
        int total = 0;
        for (int j = 1; j < n - 1; j++) {
            int mid = rating[j];
            int leftLower = 0;
            int rightHigher = 0;
            for (int i = 0; i < j; i++) {
                if (rating[i] < mid) leftLower++;
            }
            for (int k = j + 1; k < n; k++) {
                if (rating[k] > mid) rightHigher++;
            }
            int leftHigher = j - leftLower;
            int rightLower = (n - 1 - j) - rightHigher;
            int rising = leftLower * rightHigher;
            int falling = leftHigher * rightLower;
            int teams = rising + falling;
            total += teams;
        }
        return total;
    }
};
