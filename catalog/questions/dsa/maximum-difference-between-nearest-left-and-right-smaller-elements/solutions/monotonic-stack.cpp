#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNearestSmallerDiff(vector<int>& arr) {
        int n = arr.size();
        vector<int> left(n, 0), right(n, 0);
        vector<int> st;
        for (int i = 0; i < n; i++) {
            while (!st.empty() && arr[st.back()] >= arr[i]) st.pop_back();
            if (!st.empty()) left[i] = arr[st.back()];
            st.push_back(i);
        }
        st.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!st.empty() && arr[st.back()] >= arr[i]) st.pop_back();
            if (!st.empty()) right[i] = arr[st.back()];
            st.push_back(i);
        }
        int best = 0;
        for (int i = 0; i < n; i++) best = max(best, abs(left[i] - right[i]));
        return best;
    }
};
