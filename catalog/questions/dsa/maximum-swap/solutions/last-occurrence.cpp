#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumSwap(int num) {
        string digits = to_string(num);
        vector<int> last(10, -1);
        for (int i = 0; i < (int)digits.size(); i++) {
            last[digits[i] - '0'] = i;
        }
        for (int i = 0; i < (int)digits.size(); i++) {
            int d = digits[i] - '0';
            for (int bigger = 9; bigger > d; bigger--) {
                if (last[bigger] > i) {
                    swap(digits[i], digits[last[bigger]]);
                    return stoi(digits);
                }
            }
        }
        return num;
    }
};
