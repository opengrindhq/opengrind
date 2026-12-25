#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int deleted = 0;
        for (size_t col = 0; col < strs[0].size(); col++) {
            string column;
            for (const string& word : strs) {
                column += word[col];
            }
            string inOrder = column;
            sort(inOrder.begin(), inOrder.end());
            if (column != inOrder) {
                deleted++;
            }
        }
        return deleted;
    }
};
