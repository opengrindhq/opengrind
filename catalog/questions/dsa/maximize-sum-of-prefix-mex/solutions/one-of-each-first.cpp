#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPrefixMexSum(vector<int>& arr) {
        vector<int> sorted = arr;
        sort(sorted.begin(), sorted.end());
        vector<int> firsts, spares;
        for (int value : sorted) {
            if (!firsts.empty() && firsts.back() == value) spares.push_back(value);
            else firsts.push_back(value);
        }
        vector<int> order = firsts;
        order.insert(order.end(), spares.begin(), spares.end());

        long long total = 0;
        int mex = 0;
        for (int placed = 1; placed <= (int)order.size(); placed++) {
            int value = order[placed - 1];
            // Only the value the MEX is waiting for can raise it.
            if (value == mex) mex++;
            total += mex;
        }
        return total;
    }
};
