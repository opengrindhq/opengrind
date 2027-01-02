#include <algorithm>
using namespace std;

class Solution {
public:
    int generateKey(int num1, int num2, int num3) {
        int key = 0;
        // Walk the places from thousands down to ones, so the key is built left to right.
        for (int place = 1000; place >= 1; place /= 10) {
            // Dividing drops every digit after this place, so the digit we want comes last.
            int fronts[] = {num1 / place, num2 / place, num3 / place};
            int digits[] = {fronts[0] % 10, fronts[1] % 10, fronts[2] % 10};
            int smallest = min({digits[0], digits[1], digits[2]});
            key = key * 10 + smallest;
        }
        return key;
    }
};
