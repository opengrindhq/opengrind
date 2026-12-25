#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& arr) {
        int n = arr.size();
        int total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j; k < n; k++) {
                    int a = 0;  // XOR of the first part, i to j - 1
                    for (int t = i; t < j; t++) a ^= arr[t];
                    int b = 0;  // XOR of the second part, j to k
                    for (int t = j; t <= k; t++) b ^= arr[t];
                    if (a == b) total++;
                }
            }
        }
        return total;
    }
};
