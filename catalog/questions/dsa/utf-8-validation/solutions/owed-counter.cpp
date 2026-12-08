#include <vector>
using namespace std;

class Solution {
public:
    bool validUtf8(vector<int>& data) {
        int owed = 0;
        for (int b : data) {
            if (owed == 0) {
                if ((b >> 7) == 0) {
                    continue;
                }
                if ((b >> 5) == 0x6) {
                    owed = 1;
                } else if ((b >> 4) == 0xE) {
                    owed = 2;
                } else if ((b >> 3) == 0x1E) {
                    owed = 3;
                } else {
                    return false;
                }
            } else {
                if ((b >> 6) != 0x2) {
                    return false;
                }
                owed--;
            }
        }
        return owed == 0;
    }
};
