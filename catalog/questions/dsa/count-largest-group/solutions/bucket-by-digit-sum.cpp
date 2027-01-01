#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countLargestGroup(int n) {
        vector<int> sizes(40, 0);
        for (int x = 1; x <= n; x++) {
            int total = 0;
            for (int rest = x; rest > 0; rest /= 10) total += rest % 10;
            sizes[total]++;
        }
        int largest = *max_element(sizes.begin(), sizes.end());
        int count = 0;
        for (int size : sizes) {
            if (size == largest) count++;
        }
        return count;
    }
};
