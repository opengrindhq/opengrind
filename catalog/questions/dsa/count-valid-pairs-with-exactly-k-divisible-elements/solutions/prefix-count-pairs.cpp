#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidPairs(vector<int>& arr, int k, int x) {
        int top = *max_element(arr.begin(), arr.end());
        vector<int> pref(top + 1, 0);
        for (int v : arr) if (v % x == 0) pref[v]++;
        for (int value = 1; value <= top; value++) pref[value] += pref[value - 1];
        int total = 0;
        int n = arr.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int lo = arr[i], hi = arr[j];
                if (lo <= hi) {
                    int upToHi = pref[hi];
                    int belowLo = pref[lo - 1];
                    int inside = upToHi - belowLo;
                    if (inside == k) total++;
                }
            }
        }
        return total;
    }
};
