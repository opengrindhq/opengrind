#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int commonDigit(int a, int b, int c) {
        set<int> kept = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9}; // before reading anything, any digit could be the one
        for (int number : {a, b, c}) {
            set<int> digits;
            for (char ch : to_string(number)) digits.insert(ch - '0');
            set<int> still;
            for (int digit : kept) {
                if (digits.count(digit)) still.insert(digit); // drop every digit this number lacks
            }
            kept = still;
        }
        int answer = kept.empty() ? -1 : *kept.begin(); // the one digit left, or -1 if none is
        return answer;
    }
};
