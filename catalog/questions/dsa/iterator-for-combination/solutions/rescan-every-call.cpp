#include <string>
using namespace std;

class CombinationIterator {
public:
    CombinationIterator(string characters, int combinationLength)
        : characters(characters), k(combinationLength) {}

    string next() {
        last = following();
        return last;
    }

    bool hasNext() { return !following().empty(); }

private:
    string characters, last;
    int k;

    // The smallest combination after the last one returned, found by checking every subset.
    // Empty when there is none.
    string following() {
        int n = characters.size();
        string best;
        for (int mask = 0; mask < 1 << n; mask++) {
            if (__builtin_popcount(mask) != k) continue;
            string s;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) s += characters[i];
            if (s > last && (best.empty() || s < best)) best = s;
        }
        return best;
    }
};
