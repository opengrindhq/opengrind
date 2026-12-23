#include <vector>
using namespace std;

class Solution {
public:
    int countOccurrences(vector<int>& arr, int target) {
        int count = 0;
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            if (value == target) count++;
        }
        return count;
    }
};
