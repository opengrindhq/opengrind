#include <string>
using namespace std;

class CidrIterator {
    long long cur, end;  // end can be 2^32, so 32 bits are not enough
public:
    CidrIterator(string block) {
        size_t slash = block.find('/');
        long long base = 0, octet = 0;
        for (size_t i = 0; i < slash; i++) {
            char ch = block[i];
            if (ch == '.') {
                base = base * 256 + octet;  // each octet is the next 8 bits
                octet = 0;
            } else {
                octet = octet * 10 + (ch - '0');
            }
        }
        base = base * 256 + octet;
        int hostBits = 32 - stoi(block.substr(slash + 1));
        long long size = 1LL << hostBits;
        long long mask = (1LL << 32) - size;  // a 1 for each fixed bit, then a 0 for each host bit
        long long first = base & mask;  // every host bit is now 0
        cur = first;
        end = first + size;  // one past the last address
    }
    bool hasNext() {
        return cur < end;
    }
    string next() {
        long long address = cur++;
        return to_string(address >> 24) + "." + to_string((address >> 16) & 255) + "." + to_string((address >> 8) & 255) + "." + to_string(address & 255);
    }
};
