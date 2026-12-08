#include <string>
using namespace std;

class Solution {
public:
    string readSlanted(string encodedText, int rows) {
        int cols = (int)encodedText.size() / rows;
        string out;
        for (int start = 0; start < cols; start++) {
            int r = 0, c = start;
            while (r < rows && c < cols) {
                out += encodedText[r * cols + c];
                r++;
                c++;
            }
        }
        while (!out.empty() && out.back() == ' ') out.pop_back();
        return out;
    }
};
