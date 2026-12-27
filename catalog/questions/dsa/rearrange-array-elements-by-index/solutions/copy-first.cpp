#include <vector>
using namespace std;

class Solution {
public:
    void rearrangeByIndex(vector<int>& arr) {
        // Keep every old value safe before anything is overwritten.
        vector<int> old = arr;
        for (int i = 0; i < (int)arr.size(); i++) {
            int named = old[i];
            arr[i] = old[named];
        }
    }
};
