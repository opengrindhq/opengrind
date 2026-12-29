#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& a, vector<int>& b) {
        vector<int> now = b;
        int n = a.size(), swaps = 0;
        for (int i = 0; i < n; i++) {
            if (now[i] != a[i]) {
                int j = i;
                while (now[j] != a[i]) j++;
                swap(now[i], now[j]);
                swaps++;
            }
        }
        return swaps;
    }
};
