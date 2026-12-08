#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestDivisors(int num) {
        vector<int> best;
        for (int target : {num + 1, num + 2}) {
            int a = (int)sqrt((double)target);
            while (target % a != 0) a--;
            vector<int> pair = {a, target / a};
            if (best.empty() || pair[1] - pair[0] < best[1] - best[0]) best = pair;
        }
        return best;
    }
};
