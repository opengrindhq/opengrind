#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubset(vector<int>& arr1, vector<int>& arr2) {
        unordered_map<int, int> counts;
        for (int value : arr1) {
            counts[value]++;
        }
        for (int value : arr2) {
            int left = counts[value];
            if (left == 0) {
                return false;
            }
            counts[value] = left - 1;
        }
        return true;
    }
};
