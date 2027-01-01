#include <vector>
using namespace std;

class Solution {
public:
    int countLargestGroup(int n) {
        vector<int> sizes;
        int placed = 0;
        int group = 0;
        while (placed < n) {
            group++;
            vector<int> members;
            for (int x = 1; x <= n; x++) {
                int total = 0;
                for (int rest = x; rest > 0; rest /= 10) total += rest % 10;
                if (total == group) members.push_back(x);
            }
            int size = (int)members.size();
            sizes.push_back(size);
            placed += size;
        }
        int largest = 0;
        for (int size : sizes) {
            if (size > largest) largest = size;
        }
        int count = 0;
        for (int size : sizes) {
            if (size == largest) count++;
        }
        return count;
    }
};
