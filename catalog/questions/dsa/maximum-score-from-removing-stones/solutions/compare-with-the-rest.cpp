#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumScore(int a, int b, int c) {
        int total = 0;
        int biggest = 0;
        for (int pile : {a, b, c}) {
            total += pile;
            biggest = max(biggest, pile);
        }
        int half = total / 2;  // every turn uses two stones
        int rest = total - biggest;  // every turn uses at least one stone from outside the biggest pile
        int score = min(half, rest);
        return score;
    }
};
