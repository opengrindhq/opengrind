#include <vector>
using namespace std;

class RLEIterator {
    vector<int> encoding;
    size_t pair;     // index of the current pair; always even
    long long left;  // elements of that pair not used up yet

public:
    RLEIterator(vector<int>& encoding) : encoding(encoding), pair(0), left(encoding[0]) {}

    int next(int n) {
        long long want = n;
        while (pair < encoding.size() && left < want) {
            want -= left;
            pair += 2;
            left = pair < encoding.size() ? encoding[pair] : 0;
        }
        if (pair >= encoding.size()) return -1;
        left -= want;
        return encoding[pair + 1];
    }
};
