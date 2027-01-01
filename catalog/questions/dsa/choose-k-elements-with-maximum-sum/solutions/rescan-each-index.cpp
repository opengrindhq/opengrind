#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findMaxSum(vector<int>& nums1, vector<int>& nums2, int k) {
        int n = nums1.size();
        vector<long long> answer;
        for (int i = 0; i < n; i++) {
            int limit = nums1[i];
            // Only a strictly smaller nums1 value counts, so position i and its ties stay out.
            vector<int> smaller;
            for (int j = 0; j < n; j++) {
                if (nums1[j] < limit) smaller.push_back(nums2[j]);
            }
            sort(smaller.begin(), smaller.end(), greater<int>());
            int taken = min(k, (int)smaller.size());
            long long total = 0;
            for (int t = 0; t < taken; t++) total += smaller[t];
            answer.push_back(total);
        }
        return answer;
    }
};
