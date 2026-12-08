#include <vector>
using namespace std;

class Solution {
public:
    long sumOfMaximums(vector<int>& nums) {
        int n = nums.size();
        vector<int> left(n), right(n), st;
        for (int i = 0; i < n; i++) {
            while (!st.empty() && nums[st.back()] < nums[i]) st.pop_back();
            left[i] = i - (st.empty() ? -1 : st.back());
            st.push_back(i);
        }
        st.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!st.empty() && nums[st.back()] <= nums[i]) st.pop_back();
            right[i] = (st.empty() ? n : st.back()) - i;
            st.push_back(i);
        }
        long total = 0;
        for (int i = 0; i < n; i++) total += (long)nums[i] * left[i] * right[i];
        return total;
    }
};
