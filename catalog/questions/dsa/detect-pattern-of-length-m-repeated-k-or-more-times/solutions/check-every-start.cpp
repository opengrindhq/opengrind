#include <vector>
using namespace std;

class Solution {
public:
    bool containsPattern(vector<int>& arr, int m, int k) {
        int length = m * k;
        for (int start = 0; start + length <= (int)arr.size(); start++) {
            bool repeats = true;
            for (int j = 0; j < length; j++) {
                int place = start + j;
                int want = arr[start + j % m]; // the same spot in the first copy of the block
                if (arr[place] != want) {
                    repeats = false;
                    break;
                }
            }
            if (repeats) {
                return true;
            }
        }
        return false;
    }
};
