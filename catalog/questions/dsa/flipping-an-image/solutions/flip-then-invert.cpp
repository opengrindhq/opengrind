#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> flipAndInvertImage(vector<vector<int>>& image) {
        vector<vector<int>> result;
        for (auto& row : image) {
            vector<int> flipped(row.rbegin(), row.rend());
            vector<int> inverted;
            for (int value : flipped) {
                inverted.push_back(1 - value);
            }
            result.push_back(inverted);
        }
        return result;
    }
};
