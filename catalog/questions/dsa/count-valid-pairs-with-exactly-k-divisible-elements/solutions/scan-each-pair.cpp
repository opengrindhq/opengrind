#include <vector>
using namespace std;

class Solution {
public:
    int countValidPairs(vector<int>& arr, int k, int x) {
        int total = 0;
        int n = arr.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int lo = arr[i], hi = arr[j];
                if (lo <= hi) {
                    int inside = 0;
                    for (int v : arr) {
                        if (lo <= v && v <= hi && v % x == 0) inside++;
                    }
                    if (inside == k) total++;
                }
            }
        }
        return total;
    }
};
