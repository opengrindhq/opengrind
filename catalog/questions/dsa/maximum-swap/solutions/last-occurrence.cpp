#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumSwap(int num) {
        string digits = to_string(num);
        vector<int> last(10, -1);  // last[d] is the last position of digit d, or -1
        for (int i = 0; i < (int)digits.size(); i++) {
            int d = digits[i] - '0';
            last[d] = i;  // a later copy replaces an earlier one
        }
        for (int i = 0; i < (int)digits.size(); i++) {
            int d = digits[i] - '0';
            // Try the biggest digit first. Its last copy is the one that moves.
            for (int bigger = 9; bigger > d; bigger--) {
                int j = last[bigger];
                if (j > i) {
                    swap(digits[i], digits[j]);
                    return stoi(digits);
                }
            }
        }
        return num;
    }
};
