#include <vector>
using namespace std;

class RLEIterator {
    vector<vector<int>> pairs;  // each entry is {elements not used up yet, value}
    size_t current;

public:
    RLEIterator(vector<int>& encoding) : current(0) {
        for (size_t i = 0; i < encoding.size(); i += 2) {
            pairs.push_back({encoding[i], encoding[i + 1]});
        }
    }

    int next(int n) {
        int want = n;
        int last = -1;
        while (want > 0 && current < pairs.size()) {
            vector<int>& pair = pairs[current];
            if (pair[0] == 0) {
                current += 1;
                continue;
            }
            pair[0] -= 1;
            last = pair[1];
            want -= 1;
        }
        return want == 0 ? last : -1;
    }
};
