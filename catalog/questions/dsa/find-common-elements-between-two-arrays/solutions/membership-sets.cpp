#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findIntersectionValues(vector<int>& nums1, vector<int>& nums2) {
        unordered_set<int> inNums1(nums1.begin(), nums1.end());
        unordered_set<int> inNums2(nums2.begin(), nums2.end());
        int answer1 = 0, answer2 = 0;
        for (int x : nums1) {
            bool inSecond = inNums2.count(x) > 0;
            if (inSecond) answer1++;
        }
        for (int y : nums2) {
            bool inFirst = inNums1.count(y) > 0;
            if (inFirst) answer2++;
        }
        return {answer1, answer2};
    }
};
