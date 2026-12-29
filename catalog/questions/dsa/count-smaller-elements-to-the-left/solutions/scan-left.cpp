#include <vector>
using namespace std;

class Solution {
public:
    int countSmallerLeft(vector<int>& arr, int k) {
        int target = arr[k];
        int count = 0;
        for (int i = 0; i < k; i++) {
            if (arr[i] < target) {
                count++;
            }
        }
        return count;
    }
};
