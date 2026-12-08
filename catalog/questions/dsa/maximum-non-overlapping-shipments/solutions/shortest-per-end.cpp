#include <vector>
using namespace std;

class Solution {
public:
    int maxShipments(vector<int>& weight) {
        vector<int> st;
        int lastEnd = -1, count = 0;
        for (int r = 0; r < (int)weight.size(); r++) {
            while (!st.empty() && weight[st.back()] <= weight[r]) st.pop_back();
            if (!st.empty() && st.back() > lastEnd) {
                count++;
                lastEnd = r;
            }
            st.push_back(r);
        }
        return count;
    }
};
