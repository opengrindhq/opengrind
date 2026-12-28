#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    int secondsToRemoveOccurrences(string s) {
        int seconds = 0;
        while (s.find("01") != string::npos) {
            string cells = s;
            size_t i = 0;
            while (i + 1 < cells.size()) {
                if (cells[i] == '0' && cells[i + 1] == '1') {
                    swap(cells[i], cells[i + 1]);
                    i += 2;  // the 1 of this pair cannot start another 01 this second
                } else {
                    i++;
                }
            }
            s = cells;
            seconds++;
        }
        return seconds;
    }
};
