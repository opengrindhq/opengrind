#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> evenOddBit(int n) {
        string digits;
        for (int rest = n; rest > 0; rest /= 2) digits.push_back(rest % 2 == 1 ? '1' : '0');
        reverse(digits.begin(), digits.end());
        int size = digits.size();
        int even = 0, odd = 0;
        for (int index = 0; index < size; index++) {
            int position = size - 1 - index;
            if (digits[index] == '1') {
                if (position % 2 == 0) even++;
                else odd++;
            }
        }
        return {even, odd};
    }
};
