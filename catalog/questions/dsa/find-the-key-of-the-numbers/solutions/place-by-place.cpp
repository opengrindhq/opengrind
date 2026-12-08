#include <algorithm>
using namespace std;

class Solution {
public:
    int generateKey(int num1, int num2, int num3) {
        int key = 0;
        // Walk the places from thousands down to ones, so the key is built left to right.
        for (int place = 1000; place >= 1; place /= 10) {
            int smallest = min({num1 / place % 10, num2 / place % 10, num3 / place % 10});
            key = key * 10 + smallest;
        }
        return key;
    }
};
