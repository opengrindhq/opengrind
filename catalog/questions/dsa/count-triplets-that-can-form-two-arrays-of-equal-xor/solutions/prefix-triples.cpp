#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& arr) {
        int n = arr.size();
        // prefix[m] is the XOR of the first m values, so any part's XOR is two of them XORed together.
        vector<int> prefix(n + 1, 0);
        for (int m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
        int total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j; k < n; k++) {
                    int end = k + 1;  // the cut after the second part
                    int a = prefix[j] ^ prefix[i];
                    int b = prefix[end] ^ prefix[j];
                    if (a == b) total++;
                }
            }
        }
        return total;
    }
};
