#include <string>
using namespace std;

class Solution {
public:
    bool isFascinating(int n) {
        int doubled = 2 * n;
        int tripled = 3 * n;
        string joined = to_string(n) + to_string(doubled) + to_string(tripled);
        if (joined.size() != 9) {
            return false;
        }
        for (int digit = 1; digit <= 9; digit++) {
            int count = 0;
            for (char character : joined) {
                if (character == '0' + digit) {
                    count++;
                }
            }
            if (count != 1) {
                return false;
            }
        }
        return true;
    }
};
