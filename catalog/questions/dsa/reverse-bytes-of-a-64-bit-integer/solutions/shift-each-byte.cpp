#include <cstdint>
#include <string>
using namespace std;

class Solution {
public:
    string reverseBytes(string x) {
        uint64_t value = stoull(x), result = 0;
        for (int i = 0; i < 8; i++) {
            result = (result << 8) | (value & 0xFF);
            value >>= 8;
        }
        return to_string(result);
    }
};
