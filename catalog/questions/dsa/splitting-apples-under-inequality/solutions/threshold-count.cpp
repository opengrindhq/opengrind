#include <algorithm>
using namespace std;

class Solution {
public:
    int countSplits(int a, int b, int c) {
        long long total = (long long)b + c - a;
        long long low = total < 0 ? 0 : total / 2 + 1;
        long long count = c - low + 1;
        return (int)max(0LL, count);
    }
};
