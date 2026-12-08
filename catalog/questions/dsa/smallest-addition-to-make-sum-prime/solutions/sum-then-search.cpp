#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(long long x) {
        if (x < 2) return false;
        for (long long d = 2; d * d <= x; d++) {
            if (x % d == 0) return false;
        }
        return true;
    }

    int smallestAdditionToPrime(vector<int>& values) {
        long long total = 0;
        for (int v : values) total += v;
        long long gap = 0;
        while (!isPrime(total + gap)) gap++;
        return (int)gap;
    }
};
