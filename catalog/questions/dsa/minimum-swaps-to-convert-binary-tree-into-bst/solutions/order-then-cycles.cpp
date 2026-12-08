#include <algorithm>
#include <stack>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& arr) {
        int n = arr.size();
        vector<int> order;
        stack<int> st;
        int cur = 0;
        while (cur < n || !st.empty()) {
            while (cur < n) {
                st.push(cur);
                cur = 2 * cur + 1;
            }
            cur = st.top();
            st.pop();
            order.push_back(cur);
            cur = 2 * cur + 2;
        }
        vector<int> sortedVals(arr);
        sort(sortedVals.begin(), sortedVals.end());
        unordered_map<int, int> rank;
        for (int k = 0; k < n; k++) rank[sortedVals[k]] = k;
        vector<int> perm(n);
        for (int i = 0; i < n; i++) perm[i] = order[rank[arr[i]]];
        vector<bool> seen(n, false);
        int cycles = 0;
        for (int i = 0; i < n; i++) {
            if (!seen[i]) {
                cycles++;
                int j = i;
                while (!seen[j]) {
                    seen[j] = true;
                    j = perm[j];
                }
            }
        }
        return n - cycles;
    }
};
