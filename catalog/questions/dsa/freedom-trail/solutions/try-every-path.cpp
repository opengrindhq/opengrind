#include <algorithm>
#include <climits>
#include <cstdlib>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
    string key;
    int r;
    map<char, vector<int>> copies;

    // Fewest steps to spell the word from letter i on when dial position at is under the pointer.
    int spell(int i, int at) {
        if (i == (int)key.size()) return 0;
        char letter = key[i];
        int best = INT_MAX;
        for (int to : copies[letter]) {
            int gap = abs(at - to);
            int turns = min(gap, r - gap);  // the shorter way round
            int after = spell(i + 1, to);
            int total = turns + 1 + after;
            best = min(best, total);
        }
        return best;
    }

public:
    int findRotateSteps(string ring, string key) {
        this->key = key;
        r = ring.size();
        copies.clear();
        for (int i = 0; i < r; i++) copies[ring[i]].push_back(i);
        int fewest = spell(0, 0);
        return fewest;
    }
};
