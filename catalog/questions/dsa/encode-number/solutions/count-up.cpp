#include <string>
using namespace std;

class Solution {
public:
    string encodeNumber(int num) {
        string bits = "1";  // the number 1 in binary
        for (long long value = 2; value <= (long long)num + 1; value++) {
            // Add one: the 1s at the end turn to 0, and the digit before them turns to 1.
            int place = (int)bits.size() - 1;
            while (place >= 0 && bits[place] == '1') {
                bits[place] = '0';
                place--;
            }
            if (place >= 0) {
                bits[place] = '1';
            } else {
                bits.insert(bits.begin(), '1');  // every digit was 1, so the number grows by a digit
            }
        }
        return bits.substr(1);
    }
};
