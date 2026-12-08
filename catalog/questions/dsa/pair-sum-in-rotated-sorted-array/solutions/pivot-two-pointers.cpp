#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPairWithSum(vector<int>& arr, int k) {
        int n = arr.size();
        int p = min_element(arr.begin(), arr.end()) - arr.begin();
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int s = arr[(p + lo) % n] + arr[(p + hi) % n];
            if (s == k) return true;
            if (s < k) lo++;
            else hi--;
        }
        return false;
    }
};
