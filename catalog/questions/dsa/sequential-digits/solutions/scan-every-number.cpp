#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sequentialDigits(int low, int high) {
        vector<int> result;
        for (int number = low; number <= high; number++) {
            vector<int> digits;
            for (int rest = number; rest > 0; rest /= 10) {
                digits.insert(digits.begin(), rest % 10);
            }
            bool sequential = true;
            for (int i = 0; i + 1 < (int)digits.size(); i++) {
                if (digits[i + 1] != digits[i] + 1) {
                    sequential = false;
                    break;
                }
            }
            if (sequential) {
                result.push_back(number);
            }
        }
        return result;
    }
};
