#include <vector>
using namespace std;

class Solution {
public:
    vector<int> grayCode(int n) {
        vector<int> seq{0};
        for (int bit = 0; bit < n; bit++) {
            int top = 1 << bit;
            int size = (int)seq.size();
            for (int i = size - 1; i >= 0; i--) {
                seq.push_back(seq[i] | top);
            }
        }
        return seq;
    }
};
