#include <vector>
using namespace std;

class Solution {
public:
    bool containsPattern(vector<int>& arr, int m, int k) {
        int needed = m * (k - 1);
        int run = 0;
        for (int i = 0; i + m < (int)arr.size(); i++) {
            int ahead = i + m;
            if (arr[i] == arr[ahead]) {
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
