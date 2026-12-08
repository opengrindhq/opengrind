#include <vector>
using namespace std;

class Solution {
public:
    int numTeams(vector<int>& rating) {
        int n = rating.size();
        int total = 0;
        for (int j = 1; j < n - 1; j++) {
            int leftLower = 0;
            int rightHigher = 0;
            for (int i = 0; i < j; i++) {
                if (rating[i] < rating[j]) leftLower++;
            }
            for (int k = j + 1; k < n; k++) {
                if (rating[k] > rating[j]) rightHigher++;
            }
            int leftHigher = j - leftLower;
            int rightLower = (n - 1 - j) - rightHigher;
            total += leftLower * rightHigher + leftHigher * rightLower;
        }
        return total;
    }
};
