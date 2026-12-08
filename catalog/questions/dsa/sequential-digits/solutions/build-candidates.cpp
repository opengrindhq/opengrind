#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sequentialDigits(int low, int high) {
        vector<int> result;
        // Lengths and first digits both go up, so the candidates come out in increasing order.
        for (int length = 1; length <= 9; length++) {
            for (int first = 1; first + length - 1 <= 9; first++) {
                int number = 0;
                for (int digit = first; digit < first + length; digit++) {
                    number = number * 10 + digit;
                }
                if (number >= low && number <= high) {
                    result.push_back(number);
                }
            }
        }
        return result;
    }
};
