#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int calculateWeight(string formula) {
        vector<int> atoms;
        size_t i = 0, n = formula.size();
        while (i < n) {
            char letter = formula[i];
            int weight = letter == 'C' ? 12 : letter == 'H' ? 1 : 16;
            i++;
            int count = 1;
            if (i < n && formula[i] >= '0' && formula[i] <= '9') {
                count = formula[i] - '0';
                i++;
            }
            for (int k = 0; k < count; k++) {
                atoms.push_back(weight);
            }
        }
        int total = 0;
        for (int atom : atoms) {
            total += atom;
        }
        return total;
    }
};
