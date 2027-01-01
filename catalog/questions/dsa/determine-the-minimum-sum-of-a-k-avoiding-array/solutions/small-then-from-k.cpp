#include <algorithm>
using namespace std;

class Solution {
    int runSum(int first, int last) {
        // The sum of first, first + 1, ..., last. An empty run, where last is first - 1, gives 0.
        int count = last - first + 1;
        return (first + last) * count / 2;
    }

public:
    int minimumSum(int n, int k) {
        int half = k / 2;
        // Two different numbers up to half add up to less than k, so none of them clash.
        int small = min(n, half);
        int smallSum = runSum(1, small);
        int total = smallSum;
        int rest = n - small;
        // The rest are k, k + 1, and so on. Any pair that includes one of them adds up to more than k.
        int last = k + rest - 1;
        int restSum = runSum(k, last);
        total += restSum;
        return total;
    }
};
