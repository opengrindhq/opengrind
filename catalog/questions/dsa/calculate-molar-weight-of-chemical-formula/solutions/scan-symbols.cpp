#include <string>
using namespace std;

class Solution {
public:
    int calculateWeight(string formula) {
        int total = 0;
        size_t i = 0, n = formula.size();
        while (i < n) {
            char c = formula[i];
            int weight = c == 'C' ? 12 : c == 'H' ? 1 : 16;
            i++;
            int count = 1;
            if (i < n && formula[i] >= '0' && formula[i] <= '9') {
                count = formula[i] - '0';
                i++;
            }
            total += weight * count;
        }
        return total;
    }
};
