#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeAlternating(vector<int>& arr) {
        int n = arr.size();
        for (int place = 0; place < n; place++) {
            bool wantNonneg = place % 2 == 0;
            int found = -1;
            for (int j = place; j < n; j++) {
                if ((arr[j] >= 0) == wantNonneg) {
                    found = j;
                    break;
                }
            }
            if (found == -1) break;
            swap(arr[place], arr[found]);
        }
        return arr;
    }
};
