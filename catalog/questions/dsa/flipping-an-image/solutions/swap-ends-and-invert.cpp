#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> flipAndInvertImage(vector<vector<int>>& image) {
        vector<vector<int>> result = image;
        for (auto& row : result) {
            int left = 0;
            int right = (int)row.size() - 1;
            while (left <= right) {
                int a = row[left];
                int b = row[right];
                row[left] = 1 - b;
                row[right] = 1 - a;
                left++;
                right--;
            }
        }
        return result;
    }
};
