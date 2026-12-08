#include <vector>
using namespace std;

class Solution {
public:
    void divideByFourInPlace(vector<int>& arr) {
        for (int& v : arr) {
            int q = v / 4;
            v = q > 0 ? q : -1;
        }
    }
};
