#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFinal(vector<int>& values) {
        int n = values.size();
        int total = values[0] + values[n - 1];
        for (int i = 2; i < n - 2; i += 2) {
            total += max(0, values[i]);
        }
        return total;
    }
};
