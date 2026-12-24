#include <vector>
using namespace std;

class Solution {
public:
    vector<int> plusOne(vector<int>& digits) {
        vector<int> result = digits;
        for (int i = (int)result.size() - 1; i >= 0; i--) {
            int digit = result[i];
            int total = digit + 1;
            if (digit < 9) {
                result[i] = total;
                return result;
            }
            result[i] = 0; // total is 10: write 0 and add one to the digit on the left
        }
        result.insert(result.begin(), 1); // every digit was 9
        return result;
    }
};
