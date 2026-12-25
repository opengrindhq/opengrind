#include <vector>
#include <cstdlib>
using namespace std;

class Solution {
public:
    int countGoodTriplets(vector<int>& arr, int a, int b, int c) {
        int n = arr.size();
        int count = 0;
        for (int i = 0; i < n; ++i) {
            for (int j = i + 1; j < n; ++j) {
                int gapIj = abs(arr[i] - arr[j]);
                if (gapIj > a) continue; // every triple starting with this pair fails
                for (int k = j + 1; k < n; ++k) {
                    int gapJk = abs(arr[j] - arr[k]);
                    int gapIk = abs(arr[i] - arr[k]);
                    bool good = gapJk <= b && gapIk <= c;
                    if (good) ++count;
                }
            }
        }
        return count;
    }
};
