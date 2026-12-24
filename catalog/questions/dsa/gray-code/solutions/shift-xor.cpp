#include <vector>
using namespace std;

class Solution {
public:
    vector<int> grayCode(int n) {
        vector<int> seq;
        for (int i = 0; i < (1 << n); i++) {
            int half = i >> 1;
            int value = i ^ half;
            seq.push_back(value);
        }
        return seq;
    }
};
