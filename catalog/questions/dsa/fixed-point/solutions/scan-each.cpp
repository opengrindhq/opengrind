#include <vector>
using namespace std;

class Solution {
public:
    int fixedPoint(vector<int>& arr) {
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            if (value == i) {
                return i;
            }
        }
        return -1;
    }
};
