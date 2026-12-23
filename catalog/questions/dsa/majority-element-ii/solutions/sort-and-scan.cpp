#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        int n = nums.size();
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> result;
        int start = 0;
        while (start < n) {
            int value = ordered[start];
            int end = start;
            while (end < n && ordered[end] == value) end++;
            int count = end - start; // the length of this run
            int tripled = 3 * count;
            if (tripled > n) result.push_back(value);
            start = end;
        }
        return result;
    }
};
