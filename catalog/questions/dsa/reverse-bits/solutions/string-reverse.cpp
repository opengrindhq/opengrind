#include <bitset>
#include <string>
using namespace std;

class Solution {
public:
    long long reverseBits(long long n) {
        string bits = bitset<32>((unsigned long long)n).to_string();  // n as 32 binary digits, highest bit first
        string flipped(bits.rbegin(), bits.rend());                   // the same digits in the opposite order
        long long result = (long long)stoull(flipped, nullptr, 2);
        return result;
    }
};
