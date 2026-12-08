#include <vector>
using namespace std;

class Solution {
public:
    int largestElement(vector<int>& arr) {
        int best = arr[0];
        for (size_t i = 1; i < arr.size(); i++) {
            if (arr[i] > best) best = arr[i];
        }
        return best;
    }
};
