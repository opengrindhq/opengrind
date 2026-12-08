#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int deleted = 0;
        for (size_t col = 0; col < strs[0].size(); col++) {
            for (size_t row = 1; row < strs.size(); row++) {
                if (strs[row][col] < strs[row - 1][col]) {
                    deleted++;
                    break;
                }
            }
        }
        return deleted;
    }
};
