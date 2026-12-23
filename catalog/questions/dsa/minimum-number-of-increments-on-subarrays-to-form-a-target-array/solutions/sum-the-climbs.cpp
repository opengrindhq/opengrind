#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOperations(vector<int>& target) {
        int total = 0;
        int previous = 0;  // nothing stands before the first column
        for (int i = 0; i < (int)target.size(); i++) {
            int value = target[i];
            int rise = value - previous;
            // At most `previous` operations can carry on from the left, so the rest must start here.
            if (rise > 0) {
                total += rise;
            }
            previous = value;
        }
        return total;
    }
};
