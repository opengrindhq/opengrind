#include <string>
using namespace std;

class Solution {
public:
    string maximumBinaryString(string binary) {
        string cells = binary;
        // Where the zero we are keeping stands now. -1 until we meet one.
        int lone = -1;
        for (int i = 0; i < (int)cells.size(); i++) {
            if (cells[i] == '1') {
                continue;
            }
            if (lone == -1) {
                lone = i;
                continue;
            }
            // Step this zero left, one 10 -> 01 at a time, until it touches the kept zero.
            for (int left = i - 1; left > lone; left--) {
                replace(cells, left, "01");
            }
            // Now they are a 00 pair. Make it 10, and the kept zero is one place further right.
            replace(cells, lone, "10");
            lone++;
        }
        return cells;
    }

private:
    void replace(string& cells, int left, const char* pair) {
        cells[left] = pair[0];
        cells[left + 1] = pair[1];
    }
};
