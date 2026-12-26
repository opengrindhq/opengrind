#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int deleted = 0;
        for (size_t col = 0; col < strs[0].size(); col++) {
            for (size_t row = 1; row < strs.size(); row++) {
                char above = strs[row - 1][col];
                char letter = strs[row][col];
                if (letter < above) {
                    deleted++;
                    break;
                }
            }
        }
        return deleted;
    }
};
