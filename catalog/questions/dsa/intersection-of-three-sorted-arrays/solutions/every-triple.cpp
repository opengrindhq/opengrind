#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersectionOfThree(vector<int>& arr1, vector<int>& arr2, vector<int>& arr3) {
        vector<int> result;
        for (int x : arr1) {
            bool found = false;
            for (int y : arr2) {
                for (int z : arr3) {
                    if (x == y && y == z) found = true;
                }
            }
            if (found) result.push_back(x);
        }
        return result;
    }
};
