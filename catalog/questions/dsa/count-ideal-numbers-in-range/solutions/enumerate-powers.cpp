#include <vector>
using namespace std;

class Solution {
public:
    int countIdealNumbersInRange(int low, int high) {
        int count = 0;
        for (long long p3 = 1; p3 <= high; p3 *= 3) {
            for (long long v = p3; v <= high; v *= 5) {
                if (v >= low) count++;
            }
        }
        return count;
    }
};
