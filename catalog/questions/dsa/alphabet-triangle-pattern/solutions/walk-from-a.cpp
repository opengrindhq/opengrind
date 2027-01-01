#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> alphabetTriangle(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            int skip = i - 1;
            int walked = skip + i;
            char letter = 'A';
            string row;
            for (int step = 0; step < walked; step++) {
                if (step >= skip) {
                    row += letter;
                }
                letter++;
            }
            rows.push_back(row);
        }
        return rows;
    }
};
