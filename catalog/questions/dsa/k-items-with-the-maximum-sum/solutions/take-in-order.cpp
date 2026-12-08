#include <algorithm>
using namespace std;

class Solution {
public:
    int kItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k) {
        int onesTaken = min(k, numOnes);
        int negTaken = max(0, k - numOnes - numZeros);
        return onesTaken - negTaken;
    }
};
