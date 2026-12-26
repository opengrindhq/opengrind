#include <vector>
using namespace std;

class Solution {
public:
    int minStartValue(vector<int>& nums) {
        int start = 1;
        while (true) {
            int total = start;
            bool ok = true;
            for (int value : nums) {
                total += value;
                if (total < 1) {
                    ok = false;
                    break;
                }
            }
            if (ok) {
                return start;
            }
            start += 1;
        }
    }
};
