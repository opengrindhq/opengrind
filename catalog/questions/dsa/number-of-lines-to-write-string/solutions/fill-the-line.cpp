#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberOfLines(vector<int>& widths, string s) {
        int lines = 1;
        int width = 0;
        for (char ch : s) {
            int w = widths[ch - 'a'];
            int needed = width + w;
            if (needed > 100) {
                lines++;
                width = w;
            } else {
                width = needed;
            }
        }
        return {lines, width};
    }
};
