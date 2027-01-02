#include <algorithm>
using namespace std;

class Solution {
public:
    long long countDistributions(int n) {
        long long count = 0;
        for (int a = 1; a < n; a++) {
            for (int b = 1; b < n - a; b++) {
                int c = n - a - b;
                int top = max(a, max(b, c));
                int holders = 0;
                if (a == top) holders++;
                if (b == top) holders++;
                if (c == top) holders++;
                if (holders == 1) count++;
            }
        }
        return count;
    }
};
