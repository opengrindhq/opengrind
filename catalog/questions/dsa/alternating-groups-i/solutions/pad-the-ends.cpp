#include <vector>
using namespace std;

class Solution {
public:
    int numberOfAlternatingGroups(vector<int>& colors) {
        int n = colors.size();
        vector<int> padded;
        padded.push_back(colors[n - 1]);
        for (int color : colors) padded.push_back(color);
        padded.push_back(colors[0]);
        int count = 0;
        for (int p = 1; p <= n; p++) {
            int left = padded[p - 1];
            int middle = padded[p];
            int right = padded[p + 1];
            if (middle != left && middle != right) {
                count++;
            }
        }
        return count;
    }
};
