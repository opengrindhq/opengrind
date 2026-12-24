#include <vector>
using namespace std;

class Solution {
public:
    void duplicateZeros(vector<int>& arr) {
        int n = arr.size();
        int i = 0;
        while (i < (int)arr.size()) {
            int value = arr[i];
            if (value == 0) {
                arr.insert(arr.begin() + i + 1, 0);
                i += 2;
            } else {
                i += 1;
            }
        }
        arr.resize(n);
    }
};
