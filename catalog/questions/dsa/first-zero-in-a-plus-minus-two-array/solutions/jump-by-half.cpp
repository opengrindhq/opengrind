#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int firstZeroIndex(vector<int>& values) {
        int i = 0;
        int n = (int)values.size();
        while (i < n) {
            if (values[i] == 0) {
                return i;
            }
            // No zero can be closer than half the value, since each step changes the value by 2.
            i += abs(values[i]) / 2;
        }
        return -1;
    }
};
