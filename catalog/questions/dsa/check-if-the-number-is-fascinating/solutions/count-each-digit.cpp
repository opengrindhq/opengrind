#include <string>
using namespace std;

class Solution {
public:
    bool isFascinating(int n) {
        string joined = "";
        for (int times = 1; times <= 3; times++) {
            int multiple = times * n;
            joined += to_string(multiple);
        }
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
