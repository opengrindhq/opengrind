#include <vector>
#include <stack>
using namespace std;

class Solution {
public:
    long long subArrayRanges(vector<int>& nums) {
        vector<long long> negated;
        for (int x : nums) negated.push_back(-(long long)x);
        return sumOfLargest(nums) + sumOfLargest(negated);
    }

private:
    template <typename T>
    long long sumOfLargest(const vector<T>& values) {
        int n = values.size();
        vector<long long> left(n), right(n);
        vector<int> st;
        for (int i = 0; i < n; i++) {
            while (!st.empty() && values[st.back()] < values[i]) st.pop_back();
            left[i] = i - (st.empty() ? -1 : st.back());
            st.push_back(i);
        }
        st.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!st.empty() && values[st.back()] <= values[i]) st.pop_back();
            right[i] = (st.empty() ? n : st.back()) - i;
            st.push_back(i);
        }
        long long total = 0;
        for (int i = 0; i < n; i++) total += (long long)values[i] * left[i] * right[i];
        return total;
    }
};
