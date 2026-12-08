#include <vector>
using namespace std;

class Solution {
public:
    int digitComplement(int n) {
        long long result = 0, place = 1;
        while (n > 0) {
            result += (9 - n % 10) * place;
            place *= 10;
            n /= 10;
        }
        return (int)result;
    }
};
