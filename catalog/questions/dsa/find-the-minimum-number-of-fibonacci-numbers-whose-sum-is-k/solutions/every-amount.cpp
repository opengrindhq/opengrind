#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinFibonacciNumbers(int k) {
        vector<long long> fibs = {1, 2};
        while (fibs.back() <= k) {
            fibs.push_back(fibs[fibs.size() - 1] + fibs[fibs.size() - 2]);
        }
        // fewest[amount] is the answer for that amount. Nothing is needed to make 0.
        vector<int> fewest = {0};
        for (int amount = 1; amount <= k; amount++) {
            // 1 always fits, so there is always an earlier amount to build on.
            int smallest = fewest[amount - 1];
            for (long long last : fibs) {
                if (last > amount) break;
                smallest = min(smallest, fewest[amount - last]);
            }
            int here = smallest + 1;
            fewest.push_back(here);
        }
        return fewest[k];
    }
};
