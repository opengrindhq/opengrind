#include <vector>
using namespace std;

class Solution {
public:
    int magicalString(int n) {
        vector<int> digits = {1, 2, 2};
        size_t reader = 2;
        int nextDigit = 1;
        while ((int)digits.size() < n) {
            int copies = digits[reader];
            for (int k = 0; k < copies; k++) digits.push_back(nextDigit);
            nextDigit = 3 - nextDigit;
            reader++;
        }
        int ones = 0;
        for (int k = 0; k < n; k++) ones += digits[k] == 1;
        return ones;
    }
};
