#include <string>
using namespace std;

class Solution {
public:
    string readSlanted(string encodedText, int rows) {
        int cols = (int)encodedText.size() / rows;
        string out;
        for (int start = 0; start < cols; start++) {
            int row = 0, col = start;
            while (row < rows && col < cols) {
                int position = row * cols + col;
                out += encodedText[position];
                row++;
                col++;
            }
        }
        while (!out.empty() && out.back() == ' ') out.pop_back();
        return out;
    }
};
