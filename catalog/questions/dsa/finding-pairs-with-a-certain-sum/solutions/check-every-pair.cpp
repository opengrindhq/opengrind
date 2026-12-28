#include <algorithm>
#include <vector>
using namespace std;

class FindSumPairs {
    vector<int> nums1;
    vector<int> nums2;

public:
    FindSumPairs(vector<int>& nums1, vector<int>& nums2) : nums1(nums1), nums2(nums2) {}

    void add(int index, int val) {
        nums2[index] += val;
    }

    int count(int tot) {
        int total = 0;
        for (int a : nums1) {
            vector<int> sums;  // this value with every position of nums2
            for (int b : nums2) sums.push_back(a + b);
            int found = std::count(sums.begin(), sums.end(), tot);
            total += found;
        }
        return total;
    }
};
