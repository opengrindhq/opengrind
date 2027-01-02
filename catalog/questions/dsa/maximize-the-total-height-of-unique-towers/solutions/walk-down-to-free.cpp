#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalSum(vector<int>& maximumHeight) {
        unordered_set<int> taken;
        long long total = 0;
        for (int cap : maximumHeight) {
            int height = cap;
            while (taken.count(height)) height--;
            if (height < 1) return -1;
            taken.insert(height);
            total += height;
        }
        return total;
    }
};
