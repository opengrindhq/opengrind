#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBeEqual(vector<int>& target, vector<int>& arr) {
        vector<int> items = arr;
        int n = items.size();
        for (int start = 0; start < n; start++) {
            int wanted = target[start];
            int found = start;
            while (found < n - 1 && items[found] != wanted) found++;
            if (items[found] != wanted) return false; // a reversal never makes a value that isn't there
            // The run from start to found ends with the wanted value, so reversing it puts that value first.
            reverse(items.begin() + start, items.begin() + found + 1);
        }
        return true;
    }
};
