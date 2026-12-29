#include <string>
using namespace std;

class Solution {
public:
    int numberOfBeautifulIntegers(int low, int high, int k) {
        int count = 0;
        for (int x = low; x <= high; x++) {
            if (x % k != 0) {
                continue;
            }
            string digits = to_string(x);
            int even = 0;
            for (char ch : digits) {
                if ((ch - '0') % 2 == 0) {
                    even++;
                }
            }
            int odd = (int)digits.size() - even;
            if (even == odd) {
                count++;
            }
        }
        return count;
    }
};
