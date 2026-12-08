#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string kthLargestNumber(vector<string>& nums, int k) {
        vector<string> ordered = nums;
        sort(ordered.begin(), ordered.end(), [](const string& a, const string& b) {
            if (a.size() != b.size()) {
                return a.size() > b.size();
            }
            return a > b;
        });
        return ordered[k - 1];
    }
};
