#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minUnhappiness(vector<int>& happiness) {
        vector<int> values = happiness;
        sort(values.begin(), values.end());
        int total = 0;
        for (int i = 0; i < (int)values.size(); i++) {
            int slot = i + 1;
            int gap = abs(values[i] - slot);
            total += gap;
        }
        return total;
    }
};
