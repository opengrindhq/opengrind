#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> flipAndInvertImage(vector<vector<int>>& image) {
        vector<vector<int>> result = image;
        for (int r = 0; r < (int)result.size(); r++) {
            vector<int>& row = result[r];
            int left = 0, right = (int)row.size() - 1;
            while (left <= right) { // equal on the middle cell, which still needs inverting
                int first = row[left], last = row[right];
                row[left] = 1 - last;
                row[right] = 1 - first;
                left++;
                right--;
            }
        }
        return result;
    }
};
