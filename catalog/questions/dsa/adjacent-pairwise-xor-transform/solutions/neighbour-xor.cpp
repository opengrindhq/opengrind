#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pairwiseXorTransform(vector<int>& arr) {
        int n = arr.size();
        vector<int> out(n);
        for (int i = 0; i < n - 1; i++) {
            int j = i + 1;
            int value = arr[i] ^ arr[j];
            out[i] = value;
        }
        out[n - 1] = arr[n - 1];
        return out;
    }
};
