#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubset(vector<int>& arr1, vector<int>& arr2) {
        unordered_map<int, int> counts;
        for (int x : arr1) {
            counts[x]++;
        }
        for (int x : arr2) {
            int left = counts[x];
            if (left == 0) {
                return false;
            }
            counts[x] = left - 1;
        }
        return true;
    }
};
