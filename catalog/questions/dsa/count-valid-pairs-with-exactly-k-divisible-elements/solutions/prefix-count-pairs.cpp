#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidPairs(vector<int>& arr, int k, int x) {
        int top = *max_element(arr.begin(), arr.end());
        vector<int> pref(top + 1, 0);
        for (int v : arr) if (v % x == 0) pref[v]++;
        for (int v = 1; v <= top; v++) pref[v] += pref[v - 1];
        int total = 0;
        int n = arr.size();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (arr[i] <= arr[j] && pref[arr[j]] - pref[arr[i] - 1] == k) total++;
        return total;
    }
};
