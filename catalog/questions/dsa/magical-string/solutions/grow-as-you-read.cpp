#include <vector>
using namespace std;

class Solution {
public:
    int magicalString(int n) {
        vector<int> digits = {1, 2, 2};
        int length = 3, reader = 2, nextDigit = 1;
        while (length < n) {
            int copies = digits[reader];
            vector<int> block(copies, nextDigit);
            digits.insert(digits.end(), block.begin(), block.end());
            length = digits.size();
            nextDigit = 3 - nextDigit;
            reader++;
        }

        int ones = 0;
        for (int k = 0; k < n; k++) {
            if (digits[k] == 1) ones++;
        }
        return ones;
    }
};
