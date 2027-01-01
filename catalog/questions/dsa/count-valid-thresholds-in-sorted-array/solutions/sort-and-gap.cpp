#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidThresholds(vector<int>& complexities, int a, int b) {
        vector<int> values(complexities);
        sort(values.begin(), values.end());
        int lower = values[b - 1];  // the largest value that must be below X
        int upper = values[b];  // the smallest value that must not be: X may equal it
        int count = upper - lower;
        return count;
    }
};
