#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxHeads(vector<int>& arr) {
        int heads = 0;
        for (int x : arr) heads += x;
        int best = 0, run = 0;
        for (int x : arr) {
            run = max(0, run + (x == 1 ? -1 : 1));
            best = max(best, run);
        }
        return heads + best;
    }
};
