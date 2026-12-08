#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fahrenheitTable(int start, int end, int step) {
        vector<string> rows;
        for (int f = start; f <= end; f += step) {
            int num = (f - 32) * 5;
            int c = num / 9;
            if (num % 9 != 0 && num < 0) c--;
            rows.push_back(to_string(f) + " " + to_string(c));
        }
        return rows;
    }
};
