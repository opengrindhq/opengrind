#include <vector>
using namespace std;

class Fancy {
    static const long long MOD = 1000000007LL;
    vector<long long> values;

public:
    Fancy() {}

    void append(int val) {
        values.push_back(val);
    }

    void addAll(int inc) {
        for (long long& v : values) v = (v + inc) % MOD;
    }

    void multAll(int m) {
        for (long long& v : values) v = v * m % MOD;
    }

    int getIndex(int idx) {
        return idx < (int)values.size() ? (int)values[idx] : -1;
    }
};
