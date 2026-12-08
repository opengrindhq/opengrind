#include <string>
#include <vector>
using namespace std;

class Bitset {
    int size;
    vector<int> bits;  // a real bit is the stored bit xor inverted
    int inverted = 0;  // 1 when every real bit is currently flipped
    int ones = 0;      // how many real bits are 1

    void assign(int idx, int value) {
        if ((bits[idx] ^ inverted) != value) {
            bits[idx] = value ^ inverted;
            ones += value ? 1 : -1;
        }
    }

public:
    Bitset(int size) : size(size), bits(size, 0) {}

    void fix(int idx) {
        assign(idx, 1);
    }

    void unfix(int idx) {
        assign(idx, 0);
    }

    void flip() {
        inverted ^= 1;
        ones = size - ones;
    }

    bool all() {
        return ones == size;
    }

    bool one() {
        return ones > 0;
    }

    int count() {
        return ones;
    }

    string toString() {
        string s;
        for (int bit : bits) s += (char)('0' + (bit ^ inverted));
        return s;
    }
};
