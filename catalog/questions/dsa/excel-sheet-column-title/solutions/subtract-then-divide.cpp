#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string convertToTitle(int columnNumber) {
        string letters;
        int n = columnNumber;
        while (n > 0) {
            int earlier = n - 1;       // the columns before column n
            int rows = earlier / 26;   // full rows of 26 among them
            int place = earlier % 26;  // where column n sits in its own row, 0 to 25
            char letter = static_cast<char>('A' + place);
            letters.push_back(letter);
            n = rows;  // the letters in front are the name of this column
        }
        reverse(letters.begin(), letters.end());
        return letters;
    }
};
