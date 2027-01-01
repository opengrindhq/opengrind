#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bitOperations(int n, int i) {
        vector<int> digits;  // binary digits of n, lowest position first, long enough to reach bit i
        int rest = n;
        while (rest > 0 || (int)digits.size() <= i) {
            digits.push_back(rest % 2);
            rest /= 2;
        }
        int count = 0;
        for (int digit : digits) count += digit;
        return {digits[i], rebuild(digits, i, 1), rebuild(digits, i, 0), rebuild(digits, i, 1 - digits[i]), count};
    }

private:
    int rebuild(const vector<int>& digits, int i, int newDigit) {
        int total = 0;
        for (int position = (int)digits.size() - 1; position >= 0; position--) {
            int digit = position == i ? newDigit : digits[position];
            total = total * 2 + digit;
        }
        return total;
    }
};
