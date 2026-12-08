#include <vector>
using namespace std;

class Solution {
public:
    int secondLargest(vector<int>& arr) {
        bool hasTop = false, hasSecond = false;
        int top = 0, second = 0;
        for (int x : arr) {
            if (!hasTop || x > top) {
                if (hasTop) {
                    second = top;
                    hasSecond = true;
                }
                top = x;
                hasTop = true;
            } else if (x < top && (!hasSecond || x > second)) {
                second = x;
                hasSecond = true;
            }
        }
        return hasSecond ? second : -1;
    }
};
