#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findSpecialInteger(vector<int>& arr) {
        // Counts each distinct value by reading the whole array. Correct, but slow on long arrays.
        double needed = arr.size() / 4.0;
        unordered_set<int> distinct(arr.begin(), arr.end());
        for (int value : distinct) {
            int count = 0;
            for (int x : arr) {
                if (x == value) count++;
            }
            if (count > needed) return value;
        }
        return -1;
    }
};
