#include <vector>
using namespace std;

class Solution {
public:
    int numberOfAlternatingGroups(vector<int>& colors) {
        int n = colors.size();
        int count = 0;
        for (int i = 0; i < n; i++) {
            int left = colors[(i - 1 + n) % n];
            int middle = colors[i];
            int right = colors[(i + 1) % n];
            if (middle != left && middle != right) {
                count++;
            }
        }
        return count;
    }
};
