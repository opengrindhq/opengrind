#include <algorithm>
#include <string>

class Solution {
public:
    int bitwiseComplement(int n) {
        // n in binary, with no leading zeros; 0 gives "0"
        std::string bits;
        int rest = n;
        do {
            bits += char('0' + rest % 2);
            rest /= 2;
        } while (rest > 0);
        std::reverse(bits.begin(), bits.end());

        std::string flipped;
        for (char bit : bits) {
            char opposite = bit == '0' ? '1' : '0';
            flipped += opposite;
        }
        return std::stoi(flipped, nullptr, 2);
    }
};
