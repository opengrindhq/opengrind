#include <vector>
using namespace std;

class Solution {
public:
    int findSpecialInteger(vector<int>& arr) {
        int run = arr.size() / 4 + 1;
        for (int i = 0; i + run <= (int)arr.size(); i++) {
            if (arr[i] == arr[i + run - 1]) return arr[i];
        }
        return -1;
    }
};
