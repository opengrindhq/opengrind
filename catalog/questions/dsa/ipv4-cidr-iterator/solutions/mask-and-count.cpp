#include <string>
using namespace std;

class CidrIterator {
    long long cur, end;
public:
    CidrIterator(string block) {
        size_t slash = block.find('/');
        long long base = 0, val = 0;
        for (size_t i = 0; i < slash; i++) {
            char ch = block[i];
            if (ch == '.') {
                base = (base << 8) | val;
                val = 0;
            } else {
                val = val * 10 + (ch - '0');
            }
        }
        base = (base << 8) | val;
        int hostBits = 32 - stoi(block.substr(slash + 1));
        cur = base & ~((1LL << hostBits) - 1);
        end = cur + (1LL << hostBits);
    }
    bool hasNext() {
        return cur < end;
    }
    string next() {
        long long v = cur++;
        return to_string((v >> 24) & 255) + "." + to_string((v >> 16) & 255) + "." + to_string((v >> 8) & 255) + "." + to_string(v & 255);
    }
};
