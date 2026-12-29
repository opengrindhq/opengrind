#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestDivisors(int num) {
        vector<int> best;
        int bestGap = 0;
        for (int target : {num + 1, num + 2}) {
            int a = (int)sqrt((double)target);
            int remainder = target % a;
            while (remainder > 0) {
                a--;
                remainder = target % a;
            }
            int b = target / a;
            int gap = b - a;
            if (best.empty() || gap < bestGap) {
                best = {a, b};
                bestGap = gap;
            }
        }
        return best;
    }
};
