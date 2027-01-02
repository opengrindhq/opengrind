#include <vector>
using namespace std;

class Solution {
public:
    int findMinFibonacciNumbers(int k) {
        vector<long long> fibs = {1, 2};
        while (fibs.back() <= k) {
            fibs.push_back(fibs[fibs.size() - 1] + fibs[fibs.size() - 2]);
        }
        int count = 0;
        int i = (int)fibs.size() - 1;
        long long rest = k;
        while (rest > 0) {
            // The list is in order, so the index only ever moves down while the leftover shrinks.
            while (fibs[i] > rest) i--;
            long long taken = fibs[i];
            rest -= taken;
            count++;
        }
        return count;
    }
};
