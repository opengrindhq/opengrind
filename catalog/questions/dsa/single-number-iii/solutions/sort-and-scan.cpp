#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> singleNumber(vector<int>& nums) {
        vector<int> s = nums;
        sort(s.begin(), s.end()); // equal values now sit side by side
        vector<int> out;
        int i = 0;
        while (i < (int)s.size()) {
            int value = s[i];
            if (i + 1 < (int)s.size() && s[i + 1] == value) {
                i += 2; // a pair: skip both
            } else {
                out.push_back(value); // the next box differs, or there is none
                i += 1;
            }
        }
        return out;
    }
};
