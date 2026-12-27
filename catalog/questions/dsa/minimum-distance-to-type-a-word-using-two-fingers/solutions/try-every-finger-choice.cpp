#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
    static const char FREE = '-';  // a finger that is not on any key yet
    string word;

    int gap(char a, char b) {
        if (a == FREE) return 0;  // the first key press costs nothing
        int x = a - 'A', y = b - 'A';
        return abs(x / 6 - y / 6) + abs(x % 6 - y % 6);
    }

    int cheapest(int i, char last, char other) {
        // One finger rests on `last`, the letter just typed. The other finger rests on `other`.
        if (i == (int)word.size()) return 0;
        char key = word[i];
        char mover = last;  // the finger that typed the letter before moves on
        int move = gap(mover, key);
        int keep = move + cheapest(i + 1, key, other);
        mover = other;  // or the other finger moves, and `last` is where a finger stays behind
        move = gap(mover, key);
        int swap = move + cheapest(i + 1, key, last);
        int result = min(keep, swap);
        return result;
    }

public:
    int minimumDistance(string word) {
        this->word = word;
        return cheapest(1, word[0], FREE);
    }
};
