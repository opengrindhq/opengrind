#include <vector>
using namespace std;

class Solution {
public:
    int lastIndex(vector<int>& arr, int x) {
        for (int i = (int)arr.size() - 1; i >= 0; i--) {
            if (arr[i] == x) return i;
        }
        return -1;
    }
};
