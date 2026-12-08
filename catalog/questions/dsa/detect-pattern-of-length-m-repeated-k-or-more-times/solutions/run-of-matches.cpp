#include <vector>
using namespace std;

class Solution {
public:
    bool containsPattern(vector<int>& arr, int m, int k) {
        int needed = m * (k - 1);
        int run = 0;
        for (int i = 0; i + m < (int)arr.size(); i++) {
            if (arr[i] == arr[i + m]) {
                run++;
                if (run >= needed) {
                    return true;
                }
            } else {
                run = 0;
            }
        }
        return false;
    }
};
