#include <string>
#include <vector>
using namespace std;

class Bitset {
    vector<int> bits;

public:
    Bitset(int size) : bits(size, 0) {}

    void fix(int idx) {
        bits[idx] = 1;
    }

    void unfix(int idx) {
        bits[idx] = 0;
    }

    void flip() {
        for (int& bit : bits) bit = 1 - bit;
    }

    bool all() {
        return count() == (int)bits.size();
    }

    bool one() {
        return count() > 0;
    }

    int count() {
        int ones = 0;
        for (int bit : bits) ones += bit;
        return ones;
    }

    string toString() {
        string s;
        for (int bit : bits) s += (char)('0' + bit);
        return s;
    }
};
