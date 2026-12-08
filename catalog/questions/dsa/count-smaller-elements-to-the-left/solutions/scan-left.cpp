#include <vector>
using namespace std;

class Solution {
public:
    int countSmallerLeft(vector<int>& arr, int k) {
        int count = 0;
        for (int i = 0; i < k; i++) {
            if (arr[i] < arr[k]) {
                count++;
            }
        }
        return count;
    }
};
