#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pairwiseXorTransform(vector<int>& arr) {
        int n = arr.size();
        vector<int> out(n);
        for (int i = 0; i < n - 1; i++) {
            out[i] = arr[i] ^ arr[i + 1];
        }
        out[n - 1] = arr[n - 1];
        return out;
    }
};
