#include <cmath>
using namespace std;

class Solution {
public:
    bool isFibonacci(int n) {
        long long fives = 5LL * n * n;
        bool plus = isSquare(fives + 4);
        bool minus = isSquare(fives - 4);
        return plus || minus;
    }

private:
    bool isSquare(long long value) {
        if (value < 0) return false;
        long long root = (long long)sqrt((double)value);
        while (root * root > value) root--;  // put right any rounding
        while ((root + 1) * (root + 1) <= value) root++;
        long long square = root * root;
        return square == value;
    }
};
