#include <cmath>
using namespace std;

class Solution {
public:
    int findRate(int principal, int difference) {
        return (int) llround(sqrt((double) difference * 10000 / principal));
    }
};
