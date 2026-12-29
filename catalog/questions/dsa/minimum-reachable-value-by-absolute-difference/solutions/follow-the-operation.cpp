#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    int minReachable(int a, int b) {
        // The operation adds |b| to a, so a never goes below its start.
        if (b <= 0) return a;
        int smallest = a;
        int before = -1;  // a's value one operation ago; -1 is never a real value
        while (true) {
            int after = abs(a - b);
            smallest = min(smallest, after);
            // Back where we were one operation ago: only these two values from now on.
            if (after == before) return smallest;
            before = a;
            a = after;
        }
    }
};
