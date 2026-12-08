#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string maximumDifferenceParity(vector<int>& arr) {
        int lo = *min_element(arr.begin(), arr.end());
        int hi = *max_element(arr.begin(), arr.end());
        return (hi - lo) % 2 ? "ODD" : "EVEN";
    }
};
