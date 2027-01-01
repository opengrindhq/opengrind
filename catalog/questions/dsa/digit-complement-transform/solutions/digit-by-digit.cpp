#include <vector>
using namespace std;

class Solution {
public:
    int digitComplement(int n) {
        int rest = n;
        long long total = 0, place = 1;
        while (rest > 0) {
            int digit = rest % 10;
            int mapped = 9 - digit;
            long long added = mapped * place;
            total += added;
            place *= 10;
            rest /= 10;
        }
        return (int)total;
    }
};
