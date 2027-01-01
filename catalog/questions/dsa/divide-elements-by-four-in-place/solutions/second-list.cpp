#include <vector>
using namespace std;

class Solution {
public:
    void divideByFourInPlace(vector<int>& arr) {
        vector<int> result;
        for (size_t i = 0; i < arr.size(); i++) {
            int value = arr[i];
            int quotient = value / 4;
            result.push_back(quotient > 0 ? quotient : -1);
        }
        for (size_t i = 0; i < arr.size(); i++) {
            arr[i] = result[i];
        }
    }
};
