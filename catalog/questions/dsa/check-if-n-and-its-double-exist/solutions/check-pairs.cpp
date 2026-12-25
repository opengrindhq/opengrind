#include <vector>
using namespace std;

class Solution {
public:
    bool checkIfExist(vector<int>& arr) {
        int n = (int)arr.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int twice = 2 * arr[j];
                if (i != j && arr[i] == twice) return true;
            }
        }
        return false;
    }
};
