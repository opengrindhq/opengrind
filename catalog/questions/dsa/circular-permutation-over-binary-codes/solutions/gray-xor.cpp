#include <vector>
using namespace std;

class Solution {
public:
    vector<int> circularPermutation(int n, int start) {
        vector<int> res;
        res.reserve(1 << n);
        for (int i = 0; i < (1 << n); i++) {
            int half = i >> 1;
            int code = i ^ half;
            int value = start ^ code;
            res.push_back(value);
        }
        return res;
    }
};
