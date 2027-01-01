#include <vector>
using namespace std;

class Solution {
public:
    void divideByFourInPlace(vector<int>& arr) {
        for (size_t i = 0; i < arr.size(); i++) {
            int value = arr[i];
            int quotient = value / 4;
            // Test the quotient, not the value: 1, 2 and 3 also divide to 0.
            arr[i] = quotient > 0 ? quotient : -1;
        }
    }
};
