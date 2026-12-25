#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestElement(vector<int>& arr) {
        vector<int> ordered = arr;  // a copy, so the caller's array keeps its order
        sort(ordered.begin(), ordered.end());
        int largest = ordered.back();
        return largest;
    }
};
